// ============================================================
//  QUICKCHAT - MAIN APPLICATION
// ============================================================

// ===== CONFIG =====
const API_URL = window.location.protocol === 'file:'
    ? 'http://localhost:5009'
    : window.location.origin;
const CLIENT_VERSION = '3';

// ===== DOM REFS =====
const chatBox = document.getElementById('chatBox');
const msgInput = document.getElementById('msgInput');
const sendBtn = document.getElementById('sendBtn');
const joinBtn = document.getElementById('joinBtn');
const leaveBtn = document.getElementById('leaveBtn');
const roomInput = document.getElementById('roomInput');
const userDisplay = document.getElementById('userDisplay');
const roomDisplay = document.getElementById('roomDisplay');
const roomStatus = document.getElementById('roomStatus');
const connectionStatus = document.getElementById('connectionStatus');
const debugInfo = document.getElementById('debugInfo');
const debugState = document.getElementById('debugState');
const clearDebugBtn = document.getElementById('clearDebugBtn');

// ===== STATE =====
let currentRoom = null;
let isConnected = false;
let connection = null;
let token = sessionStorage.getItem('quickchat_token');
let displayName = sessionStorage.getItem('quickchat_name') || 'User';
let myUserId = sessionStorage.getItem('quickchat_userid');
let pendingJoinMessage = null;
let myUsername = sessionStorage.getItem('quickchat_username') || '';

// ============================================================
//  UTILITY FUNCTIONS
// ============================================================

function formatTime(date) {
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
}

function debugLog(msg, level = 'info') {
    const line = document.createElement('div');
    line.className = `debug-line ${level}`;
    line.textContent = `[${new Date().toLocaleTimeString()}] ${msg}`;
    debugInfo.appendChild(line);
    debugInfo.scrollTop = debugInfo.scrollHeight;
}

function updateDebugState() {
    const state = connection?.state || 'Not created';
    debugState.textContent = `SignalR: ${state} | Room: ${currentRoom ?? 'none'}`;
}

// ============================================================
//  UI UPDATE FUNCTIONS
// ============================================================

function updateUI() {
    const dot = connectionStatus.querySelector('.status-dot');
    const text = connectionStatus.querySelector('span:last-child');
    
    if (isConnected) {
        dot.className = 'status-dot online';
        text.textContent = 'Connected';
        text.className = 'connected';
    } else {
        dot.className = 'status-dot offline';
        text.textContent = 'Disconnected';
        text.className = 'disconnected';
    }

    if (currentRoom) {
        roomDisplay.textContent = currentRoom;
        roomStatus.textContent = `In room ${currentRoom}`;
        roomStatus.style.color = '#28a745';
        msgInput.disabled = false;
        sendBtn.disabled = false;
    } else {
        roomDisplay.textContent = 'None';
        roomStatus.textContent = 'Not in any room';
        roomStatus.style.color = '#6c757d';
        msgInput.disabled = true;
        sendBtn.disabled = true;
    }

    updateDebugState();
}

function addMessage(text, type = 'system', sender = null, timestamp = null) {
    const wrapper = document.createElement('div');
    wrapper.className = `msg-wrapper ${type}`;

    const div = document.createElement('div');
    div.className = `msg ${type}`;

    if (type === 'system') {
        div.textContent = text;
    } else {
        const isMe = type === 'me';
        const senderName = isMe ? 'You' : (sender || 'Unknown');
        const senderClass = isMe ? 'me-sender' : 'other-sender';
        const time = timestamp ? formatTime(new Date(timestamp)) : formatTime(new Date());
        
        div.innerHTML = `
            <span class="sender ${senderClass}">${senderName}</span>
            ${text}
            <span class="timestamp">${time}</span>
        `;
    }

    wrapper.appendChild(div);
    chatBox.appendChild(wrapper);
    chatBox.scrollTop = chatBox.scrollHeight;
    return div;
}

// ============================================================
//  AUTHENTICATION - FIXED
// ============================================================

function getTokenFromUser() {
    if (!token) {
        token = prompt('🔑 Enter your JWT token:');
        if (token) {
            sessionStorage.setItem('quickchat_token', token);
            
            try {
                const payload = JSON.parse(atob(token.split('.')[1]));
                console.log('🔍 Full token payload:', payload);
                
                let userId = null;
                let username = null;
                
                // ✅ Priority: nameidentifier → nameid → userId → id → sid → sub (if numeric)
                const possibleIdClaims = [
                    'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
                    'nameid',
                    'userId',
                    'id',
                    'sid'
                ];
                
                for (const claim of possibleIdClaims) {
                    if (payload[claim]) {
                        const value = payload[claim];
                        if (!isNaN(parseInt(value))) {
                            userId = value;
                            console.log(`✅ Found numeric user ID in claim '${claim}':`, userId);
                            break;
                        }
                    }
                }
                
                if (!userId && payload.sub && !isNaN(parseInt(payload.sub))) {
                    userId = payload.sub;
                    console.log('✅ Found numeric user ID in sub claim:', userId);
                }
                
                username = payload.sub || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || payload.unique_name || payload.name;
                
                if (userId) {
                    myUserId = userId;
                    sessionStorage.setItem('quickchat_userid', userId);
                    console.log('✅ User ID stored:', userId);
                    debugLog(`✅ User ID: ${userId}`, 'success');
                } else {
                    console.warn('⚠️ No numeric user ID found in token');
                    debugLog('⚠️ No numeric user ID found in token', 'error');
                    if (username) {
                        myUserId = username;
                        sessionStorage.setItem('quickchat_userid', username);
                        console.log('✅ Using username as fallback:', username);
                        debugLog(`⚠️ Using username as ID: ${username}`, 'warning');
                    }
                }
                
                if (username) {
                    myUsername = username;
                    sessionStorage.setItem('quickchat_username', username);
                    console.log('✅ Username stored:', username);
                }
                
            } catch (e) {
                console.warn('Could not extract user ID from token:', e);
                debugLog('Could not extract user ID from token', 'error');
            }
            
            displayName = prompt('👤 Enter your name:', 'User') || 'User';
            sessionStorage.setItem('quickchat_name', displayName);
        }
    } else {
        myUserId = sessionStorage.getItem('quickchat_userid');
        myUsername = sessionStorage.getItem('quickchat_username') || '';
        if (myUserId) {
            console.log('✅ User ID from session:', myUserId);
            debugLog(`✅ User ID: ${myUserId}`, 'success');
        }
    }
    userDisplay.textContent = displayName;
    return !!token;
}

window.switchUser = function() {
    if (connection) connection.stop();
    sessionStorage.removeItem('quickchat_token');
    sessionStorage.removeItem('quickchat_name');
    sessionStorage.removeItem('quickchat_userid');
    sessionStorage.removeItem('quickchat_username');
    token = null;
    myUserId = null;
    myUsername = '';
    displayName = 'User';
    chatBox.innerHTML = '';
    currentRoom = null;
    isConnected = false;
    connection = null;
    updateUI();
    setTimeout(() => {
        token = null;
        if (getTokenFromUser()) startConnection();
    }, 500);
};

// ============================================================
//  SIGNALR CONNECTION
// ============================================================

function createConnection() {
    debugLog('Creating connection...');
    
    connection = new signalR.HubConnectionBuilder()
        .withUrl(`${API_URL}/chathub`, {
            accessTokenFactory: () => token
        })
        .configureLogging(signalR.LogLevel.Warning)
        .withAutomaticReconnect([0, 1000, 2000, 5000, 10000])
        .build();

    window.qc = {
        connection: connection,
        currentRoom: () => currentRoom,
        displayName: displayName,
        sendMessage: async function(roomId, text) {
            if (!connection) return { error: 'No connection' };
            try {
                await connection.invoke('SendMessage', roomId, text);
                return { success: true };
            } catch (err) {
                return { error: err.message };
            }
        }
    };

    // ===== EVENTS =====
    connection.on('ReceiveMessage', (msg) => {
        const userIdNum = parseInt(myUserId);
        const isMe = (msg.userId === userIdNum) || (myUsername && msg.displayName === myUsername);
        const type = isMe ? 'me' : 'other';
        addMessage(msg.content, type, msg.displayName, msg.sentAt);
        debugLog(`Received: ${msg.displayName} -> ${msg.content}`);
    });

    connection.on('ReceiveMessageHistory', (messages) => {
        if (messages.length === 0) return;
        debugLog(`Loading ${messages.length} history messages`);
        messages.forEach(msg => {
            const userIdNum = parseInt(myUserId);
            const isMe = (msg.userId === userIdNum) || (myUsername && msg.displayName === myUsername);
            const type = isMe ? 'me' : 'history';
            addMessage(msg.content, type, msg.displayName, msg.sentAt);
        });
        debugLog(`Loaded ${messages.length} history messages`);
    });

    connection.on('UserOnline', (userId, name) => {
        debugLog(`${name} joined`);
    });

    connection.on('UserOffline', (userId, name) => {
        debugLog(`${name || 'User'} left`);
    });

    connection.on('JoinedRoom', (roomId) => {
        currentRoom = roomId;
        if (pendingJoinMessage) {
            pendingJoinMessage.textContent = `Joined room ${roomId}`;
            pendingJoinMessage.className = 'msg system';
            pendingJoinMessage = null;
        }
        updateUI();
        debugLog(`Joined room ${roomId}`);
    });

    connection.on('LeftRoom', (roomId) => {
        currentRoom = null;
        addMessage(`Left room ${roomId}`, 'system');
        updateUI();
    });

    connection.on('Mentioned', (data) => {
        addMessage(`🔔 Mention from ${data.sender}: "${data.content}"`, 'mention');
    });

    connection.onreconnecting(() => {
        const dot = connectionStatus.querySelector('.status-dot');
        const text = connectionStatus.querySelector('span:last-child');
        dot.className = 'status-dot offline';
        text.textContent = 'Reconnecting...';
        text.className = 'disconnected';
    });

    connection.onreconnected(async () => {
        isConnected = true;
        updateUI();
        if (currentRoom) {
            try {
                await connection.invoke('JoinRoom', currentRoom);
            } catch (err) {}
        }
    });

    connection.onclose(() => {
        isConnected = false;
        currentRoom = null;
        updateUI();
    });

    return connection;
}

// ============================================================
//  ROOM ACTIONS
// ============================================================

window.joinRoom = async function() {
    const roomId = parseInt(roomInput.value);
    if (isNaN(roomId) || roomId < 1) {
        addMessage('Enter a valid room ID', 'system');
        return;
    }
    if (!isConnected) {
        addMessage('Not connected to server', 'system');
        return;
    }
    if (pendingJoinMessage) {
        pendingJoinMessage.remove();
    }
    pendingJoinMessage = addMessage(`Joining room ${roomId}...`, 'system');
    debugLog(`Joining room ${roomId}`);
    try {
        await connection.invoke('JoinRoom', roomId);
        debugLog(`JoinRoom invoked for ${roomId}`);
    } catch (err) {
        if (pendingJoinMessage) {
            pendingJoinMessage.textContent = `Join failed: ${err.message}`;
            pendingJoinMessage.className = 'msg system';
            pendingJoinMessage = null;
        }
        debugLog(`Join failed: ${err.message}`, 'error');
    }
};

window.leaveRoom = async function() {
    if (!currentRoom) {
        addMessage('Not in any room', 'system');
        return;
    }
    try {
        await connection.invoke('LeaveRoom', currentRoom);
        debugLog(`LeaveRoom invoked for ${currentRoom}`);
    } catch (err) {
        currentRoom = null;
        updateUI();
        debugLog(`Leave forced: ${err.message}`, 'error');
    }
};

// ============================================================
//  MESSAGE ACTIONS
// ============================================================

window.sendMessage = async function() {
    const text = msgInput.value.trim();
    if (!text) return;
    if (!currentRoom) {
        addMessage('Join a room first!', 'system');
        return;
    }
    if (!isConnected) {
        addMessage('Not connected!', 'system');
        return;
    }
    try {
        sendBtn.disabled = true;
        const sentMessage = await connection.invoke('SendMessage', currentRoom, text);
        msgInput.value = '';
        addMessage(sentMessage.content, 'me', 'You', sentMessage.sentAt);
        debugLog(`Message sent`, 'success');
    } catch (err) {
        addMessage(`Send failed: ${err.message}`, 'system');
        debugLog(`Send failed: ${err.message}`, 'error');
    } finally {
        sendBtn.disabled = !isConnected || !currentRoom;
        msgInput.focus();
    }
};

// ============================================================
//  STARTUP
// ============================================================

function startConnection() {
    if (!getTokenFromUser()) return;
    
    createConnection();
    
    connection.start()
        .then(() => {
            isConnected = true;
            updateUI();
            debugLog('Connected', 'success');
        })
        .catch(err => {
            debugLog(`Connection failed: ${err.message}`, 'error');
            isConnected = false;
            updateUI();
        });
}

// ============================================================
//  EVENT BINDINGS
// ============================================================

msgInput.addEventListener('keypress', (e) => {
    if (e.key === 'Enter') {
        e.preventDefault();
        window.sendMessage();
    }
});

joinBtn.onclick = window.joinRoom;
leaveBtn.onclick = window.leaveRoom;
sendBtn.onclick = window.sendMessage;

clearDebugBtn.onclick = () => {
    debugInfo.innerHTML = '';
    debugLog('Debug cleared');
};

// ============================================================
//  INIT
// ============================================================

console.log('💡 QuickChat helpers:');
console.log('  - window.qc.sendMessage(roomId, "message")');

getTokenFromUser();
startConnection();