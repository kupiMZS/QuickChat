// ============================================================
//  QUICKCHAT - MAIN APPLICATION
// ============================================================

// ===== CONFIG =====
const API_URL = window.location.protocol === 'file:'
    ? 'http://localhost:5009'
    : window.location.origin;
const CLIENT_VERSION = '7';

// ===== DOM REFS =====
const chatBox = document.getElementById('chatBox');
const msgInput = document.getElementById('msgInput');
const sendBtn = document.getElementById('sendBtn');
const suggestReplyBtn = document.getElementById('suggestReplyBtn');
const aiSuggestionStatus = document.getElementById('aiSuggestionStatus');
const aiAvailability = document.getElementById('aiAvailability');
const suggestionsPanel = document.getElementById('suggestionsPanel');
const suggestionChips = document.getElementById('suggestionChips');
const regenerateSuggestionsBtn = document.getElementById('regenerateSuggestionsBtn');
const dismissSuggestionsBtn = document.getElementById('dismissSuggestionsBtn');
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
const authOverlay = document.getElementById('authOverlay');
const authMessage = document.getElementById('authMessage');
const loginTab = document.getElementById('loginTab');
const registerTab = document.getElementById('registerTab');
const loginForm = document.getElementById('loginForm');
const registerForm = document.getElementById('registerForm');

// ===== STATE =====
let currentRoom = null;
let isConnected = false;
let connection = null;
let token = sessionStorage.getItem('quickchat_token');
let displayName = sessionStorage.getItem('quickchat_name') || 'User';
let myUserId = sessionStorage.getItem('quickchat_userid');
let pendingJoinMessage = null;
let myUsername = sessionStorage.getItem('quickchat_username') || '';
let latestIncomingMessage = null;
let aiEnabled = false;
let aiAvailable = false;
let isSuggestingReply = false;
let recentConversation = [];
let suggestionAbortController = null;
let suggestionRequestId = 0;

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

    suggestReplyBtn.hidden = !aiEnabled;
    suggestReplyBtn.disabled = !aiAvailable || !isConnected || !currentRoom || !latestIncomingMessage || isSuggestingReply;
    if (aiEnabled && !latestIncomingMessage && !isSuggestingReply) {
        suggestReplyBtn.title = 'Receive a message before requesting a suggestion';
    } else if (latestIncomingMessage) {
        suggestReplyBtn.title = 'Generate a reply to the latest incoming message';
    }

    aiAvailability.textContent = isSuggestingReply
        ? 'AI: Generating…'
        : !aiEnabled ? 'AI: Disabled' : aiAvailable ? 'AI: Ready' : 'AI: Offline';
    aiAvailability.className = `ai-availability ${isSuggestingReply ? 'busy' : aiAvailable ? 'ready' : 'offline'}`;
    regenerateSuggestionsBtn.disabled = isSuggestingReply;

    updateDebugState();
}

function rememberMessage(role, sender, content) {
    recentConversation.push({ role, sender, content });
    recentConversation = recentConversation.slice(-5);
}

function cancelSuggestionRequest() {
    suggestionRequestId += 1;
    suggestionAbortController?.abort();
    suggestionAbortController = null;
    isSuggestingReply = false;
}

function dismissSuggestions(clearStatus = true) {
    cancelSuggestionRequest();
    suggestionChips.innerHTML = '';
    suggestionsPanel.hidden = true;
    if (clearStatus) aiSuggestionStatus.textContent = '';
    updateUI();
}

function renderSuggestions(suggestions) {
    suggestionChips.innerHTML = '';
    for (const suggestion of suggestions) {
        const button = document.createElement('button');
        button.type = 'button';
        button.className = 'suggestion-chip';

        const tone = document.createElement('span');
        tone.className = 'suggestion-tone';
        tone.textContent = `${suggestion.tone}:`;
        const text = document.createElement('span');
        text.textContent = suggestion.text;
        button.append(tone, text);

        button.addEventListener('click', () => {
            const existingDraft = msgInput.value.trim();
            if (existingDraft && existingDraft !== suggestion.text &&
                !window.confirm('Replace your current draft with this suggestion?')) {
                return;
            }
            msgInput.value = suggestion.text;
            msgInput.focus();
            aiSuggestionStatus.textContent = 'Suggestion selected — edit it or press Send.';
        });
        suggestionChips.appendChild(button);
    }
    suggestionsPanel.hidden = suggestions.length === 0;
}

async function loadAiStatus() {
    try {
        const response = await fetch(`${API_URL}/api/Ai/status`, {
            headers: { Authorization: `Bearer ${token}` }
        });
        if (!response.ok) {
            aiEnabled = false;
            aiAvailable = false;
            return;
        }

        const status = await response.json();
        aiEnabled = status.enabled === true;
        aiAvailable = status.available === true;
    } catch (error) {
        aiEnabled = false;
        aiAvailable = false;
        debugLog(`Could not load AI status: ${error.message}`, 'error');
    } finally {
        updateUI();
    }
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
        
        const senderSpan = document.createElement('span');
        senderSpan.className = `sender ${senderClass}`;
        senderSpan.textContent = senderName;
        const timestampSpan = document.createElement('span');
        timestampSpan.className = 'timestamp';
        timestampSpan.textContent = time;
        div.append(senderSpan, document.createTextNode(text), timestampSpan);
    }

    wrapper.appendChild(div);
    chatBox.appendChild(wrapper);
    chatBox.scrollTop = chatBox.scrollHeight;
    return div;
}

// ============================================================
//  AUTHENTICATION
// ============================================================

function clearAuthSession() {
    sessionStorage.removeItem('quickchat_token');
    sessionStorage.removeItem('quickchat_name');
    sessionStorage.removeItem('quickchat_userid');
    sessionStorage.removeItem('quickchat_username');
    token = null;
    myUserId = null;
    myUsername = '';
    displayName = 'User';
}

function parseToken(jwt) {
    const encodedPayload = jwt.split('.')[1];
    if (!encodedPayload) throw new Error('Invalid token');
    const base64 = encodedPayload.replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, '=');
    return JSON.parse(decodeURIComponent(atob(padded).split('').map(char =>
        `%${char.charCodeAt(0).toString(16).padStart(2, '0')}`).join('')));
}

function applyToken(jwt) {
    const payload = parseToken(jwt);
    if (payload.exp && Date.now() >= payload.exp * 1000) {
        throw new Error('Your session has expired. Please sign in again.');
    }

    token = jwt;
    sessionStorage.setItem('quickchat_token', token);
    console.log('🔍 Authenticated token payload:', payload);
                
    let userId = null;
                
    const possibleIdClaims = [
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
        'nameid',
        'userId',
        'id',
        'sid'
    ];
                
    for (const claim of possibleIdClaims) {
        if (payload[claim] && !isNaN(parseInt(payload[claim]))) {
            userId = payload[claim];
            break;
        }
    }
                
    if (!userId && payload.sub && !isNaN(parseInt(payload.sub))) userId = payload.sub;
                
    const username = payload.sub || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || payload.unique_name || payload.name;
                
    myUserId = userId || username || null;
    if (myUserId) sessionStorage.setItem('quickchat_userid', myUserId);
                
    myUsername = username || '';
    if (myUsername) sessionStorage.setItem('quickchat_username', myUsername);

    // The API issues the display name from the registered user record.
    displayName = payload.displayName || username || 'User';
    sessionStorage.setItem('quickchat_name', displayName);
    userDisplay.textContent = displayName;
}

function showAuth(message = '') {
    authMessage.textContent = message;
    authMessage.className = 'auth-message';
    authOverlay.hidden = false;
    document.getElementById('loginUsername').focus();
}

function hideAuth() {
    authMessage.textContent = '';
    authOverlay.hidden = true;
}

function selectAuthMode(mode) {
    const isLogin = mode === 'login';
    loginForm.hidden = !isLogin;
    registerForm.hidden = isLogin;
    loginTab.classList.toggle('active', isLogin);
    registerTab.classList.toggle('active', !isLogin);
    loginTab.setAttribute('aria-selected', isLogin);
    registerTab.setAttribute('aria-selected', !isLogin);
    authMessage.textContent = '';
    (isLogin ? document.getElementById('loginUsername') : document.getElementById('registerUsername')).focus();
}

async function authenticate(username, password) {
    const response = await fetch(`${API_URL}/api/Auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password })
    });
    const result = await response.json().catch(() => ({}));
    if (!response.ok || !result.token) throw new Error(result.message || 'Sign in failed.');
    applyToken(result.token);
    hideAuth();
    await startConnection();
}

window.switchUser = async function() {
    if (connection) await connection.stop();
    clearAuthSession();
    latestIncomingMessage = null;
    aiEnabled = false;
    aiAvailable = false;
    isSuggestingReply = false;
    aiSuggestionStatus.textContent = '';
    recentConversation = [];
    cancelSuggestionRequest();
    suggestionChips.innerHTML = '';
    suggestionsPanel.hidden = true;
    chatBox.innerHTML = '';
    currentRoom = null;
    isConnected = false;
    connection = null;
    updateUI();
    showAuth();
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
        if (!isMe) {
            dismissSuggestions(false);
            latestIncomingMessage = msg.content;
            rememberMessage('incoming', msg.displayName || 'User', msg.content);
            aiSuggestionStatus.textContent = 'New message received — smart replies are available.';
            updateUI();
        } else {
            rememberMessage('outgoing', displayName, msg.content);
        }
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
            rememberMessage(isMe ? 'outgoing' : 'incoming', msg.displayName || 'User', msg.content);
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
        latestIncomingMessage = null;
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
        dismissSuggestions();
        latestIncomingMessage = null;
        recentConversation = [];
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
        dismissSuggestions();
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
    dismissSuggestions();
    latestIncomingMessage = null;
    recentConversation = [];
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
        dismissSuggestions();
        latestIncomingMessage = null;
        recentConversation = [];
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
        rememberMessage('outgoing', displayName, sentMessage.content);
        latestIncomingMessage = null;
        dismissSuggestions();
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

window.suggestReply = async function() {
    if (!aiEnabled || !aiAvailable || !latestIncomingMessage || isSuggestingReply) return;

    cancelSuggestionRequest();
    const requestId = suggestionRequestId;
    suggestionAbortController = new AbortController();
    isSuggestingReply = true;
    aiSuggestionStatus.textContent = '✨ Generating a reply…';
    suggestionsPanel.hidden = true;
    updateUI();

    try {
        const response = await fetch(`${API_URL}/api/Ai/smartreply`, {
            method: 'POST',
            headers: {
                Authorization: `Bearer ${token}`,
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                message: latestIncomingMessage,
                messages: recentConversation
            }),
            signal: suggestionAbortController.signal
        });
        const result = await response.json().catch(() => ({}));

        if (requestId !== suggestionRequestId) return;

        if (!response.ok) {
            throw new Error(result.error || `AI request failed (${response.status})`);
        }
        const suggestions = Array.isArray(result.suggestions) && result.suggestions.length
            ? result.suggestions
            : result.reply ? [{ tone: 'Friendly', text: result.reply }] : [];
        if (suggestions.length === 0) {
            throw new Error('AI returned an empty suggestion');
        }

        renderSuggestions(suggestions);
        aiAvailable = true;
        aiSuggestionStatus.textContent = 'Choose a suggestion, regenerate, or dismiss.';
        debugLog(`${suggestions.length} smart replies generated`, 'success');
    } catch (error) {
        if (error.name === 'AbortError') return;
        if (error.message.includes('503') || error.message.includes('unavailable')) {
            aiAvailable = false;
        }
        aiSuggestionStatus.textContent = `Could not generate a suggestion: ${error.message}`;
        debugLog(`Smart reply failed: ${error.message}`, 'error');
    } finally {
        if (requestId === suggestionRequestId) {
            isSuggestingReply = false;
            suggestionAbortController = null;
            updateUI();
        }
    }
};

// ============================================================
//  STARTUP
// ============================================================

async function startConnection() {
    if (!token || connection?.state === signalR.HubConnectionState.Connected) return;
    createConnection();
    try {
        await connection.start();
        isConnected = true;
        updateUI();
        debugLog('Connected', 'success');
        loadAiStatus();
    } catch (err) {
        debugLog(`Connection failed: ${err.message}`, 'error');
        isConnected = false;
        updateUI();
        if (String(err.message).includes('401')) {
            clearAuthSession();
            showAuth('Your session is invalid or expired. Please sign in again.');
        }
    }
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
suggestReplyBtn.onclick = window.suggestReply;
regenerateSuggestionsBtn.onclick = window.suggestReply;
dismissSuggestionsBtn.onclick = () => dismissSuggestions();
loginTab.onclick = () => selectAuthMode('login');
registerTab.onclick = () => selectAuthMode('register');

loginForm.onsubmit = async event => {
    event.preventDefault();
    const button = loginForm.querySelector('button[type="submit"]');
    button.disabled = true;
    authMessage.textContent = 'Signing in…';
    try {
        await authenticate(loginForm.username.value.trim(), loginForm.password.value);
        loginForm.password.value = '';
    } catch (error) {
        authMessage.textContent = error.message;
    } finally {
        button.disabled = false;
    }
};

registerForm.onsubmit = async event => {
    event.preventDefault();
    const button = registerForm.querySelector('button[type="submit"]');
    button.disabled = true;
    authMessage.textContent = 'Creating your account…';
    try {
        const values = Object.fromEntries(new FormData(registerForm));
        const response = await fetch(`${API_URL}/api/Auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(values)
        });
        const result = await response.json().catch(() => ({}));
        if (!response.ok) {
            const details = Array.isArray(result.errors) ? ` ${result.errors.join(' ')}` : '';
            throw new Error((result.message || 'Registration failed.') + details);
        }
        authMessage.textContent = 'Account created. Signing you in…';
        authMessage.className = 'auth-message success';
        await authenticate(values.username, values.password);
        registerForm.reset();
    } catch (error) {
        authMessage.className = 'auth-message';
        authMessage.textContent = error.message;
    } finally {
        button.disabled = false;
    }
};

clearDebugBtn.onclick = () => {
    debugInfo.innerHTML = '';
    debugLog('Debug cleared');
};

// ============================================================
//  INIT
// ============================================================

console.log('💡 QuickChat helpers:');
console.log('  - window.qc.sendMessage(roomId, "message")');

if (token) {
    try {
        applyToken(token);
        hideAuth();
        startConnection();
    } catch (error) {
        clearAuthSession();
        showAuth(error.message);
    }
} else {
    showAuth();
}
