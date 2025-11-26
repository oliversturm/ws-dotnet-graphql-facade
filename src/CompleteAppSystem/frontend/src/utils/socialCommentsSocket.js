import { io } from 'socket.io-client';

let socket = null;
// Track all active contexts (multiple components can be in different rooms)
const activeContexts = new Set();

export const connectToSocialComments = () => {
  if (socket && socket.connected) {
    return socket;
  }

  // Connect to the social-comments service through the proxy
  // Use root namespace but specify the proxy path
  socket = io('/', {
    path: '/social-comments/socket.io',
    transports: ['websocket', 'polling'],
  });

  socket.on('connect', () => {
    console.log('Connected to social comments service');
  });

  socket.on('disconnect', () => {
    console.log('Disconnected from social comments service');
  });

  socket.on('error', (error) => {
    console.error('Socket error:', error);
  });

  return socket;
};

export const registerContext = (context) => {
  if (!socket) {
    socket = connectToSocialComments();
  }

  // Only register if not already registered (component might re-register same context)
  if (!activeContexts.has(context)) {
    socket.emit('register:context', context);
    activeContexts.add(context);
    console.log(`Registered context: ${context}, active contexts:`, Array.from(activeContexts));
  }

  return socket;
};

export const unregisterContext = (context) => {
  if (socket && context && activeContexts.has(context)) {
    socket.emit('unregister:context', context);
    activeContexts.delete(context);
    console.log(`Unregistered context: ${context}, active contexts:`, Array.from(activeContexts));
  }
};

export const sendEditingUpdate = (context, commentId, comment) => {
  if (socket) {
    socket.emit('comment:editing', { context, commentId, comment });
  }
};

export const cancelEditing = (context, commentId) => {
  if (socket) {
    socket.emit('comment:editing:cancel', { context, commentId });
  }
};

export const createComment = (context, viewname, comment) => {
  if (socket) {
    socket.emit('comment:create', { context, viewname, comment });
  }
};

export const saveComment = (context, id, comment) => {
  if (socket) {
    socket.emit('comment:save', { context, id, comment });
  }
};

// Context-specific event listeners
// Each CommentsPanel instance registers for its own context-specific events
export const onCommentCreated = (context, callback) => {
  if (socket) {
    socket.on(`comment:created:${context}`, callback);
  }
};

export const onCommentUpdated = (context, callback) => {
  if (socket) {
    socket.on(`comment:updated:${context}`, callback);
  }
};

export const onCommentEditing = (context, callback) => {
  if (socket) {
    socket.on(`comment:editing:${context}`, callback);
  }
};

export const onCommentEditingCancel = (context, callback) => {
  if (socket) {
    socket.on(`comment:editing:cancel:${context}`, callback);
  }
};

export const offCommentCreated = (context, callback) => {
  if (socket) {
    socket.off(`comment:created:${context}`, callback);
  }
};

export const offCommentUpdated = (context, callback) => {
  if (socket) {
    socket.off(`comment:updated:${context}`, callback);
  }
};

export const offCommentEditing = (context, callback) => {
  if (socket) {
    socket.off(`comment:editing:${context}`, callback);
  }
};

export const offCommentEditingCancel = (context, callback) => {
  if (socket) {
    socket.off(`comment:editing:cancel:${context}`, callback);
  }
};

export const disconnectSocket = () => {
  if (socket) {
    socket.disconnect();
    socket = null;
    currentContext = null;
  }
};
