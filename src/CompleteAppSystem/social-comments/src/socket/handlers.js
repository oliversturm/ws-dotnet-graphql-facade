import { createComment, updateComment, getViewnameColor } from '../db/arangodb.js';

export const registerSocketHandlers = (io) => {
  io.on('connection', (socket) => {
    console.log(`Client connected: ${socket.id}`);

    // Handle context registration (join room)
    socket.on('register:context', (context) => {
      if (!context) {
        socket.emit('error', { message: 'Context is required for registration' });
        return;
      }

      console.log(`Client ${socket.id} joining context: ${context}`);
      socket.join(context);
      socket.emit('registered', { context });
    });

    // Handle context unregistration (leave room)
    socket.on('unregister:context', (context) => {
      if (!context) {
        socket.emit('error', { message: 'Context is required for unregistration' });
        return;
      }

      console.log(`Client ${socket.id} leaving context: ${context}`);
      socket.leave(context);
      socket.emit('unregistered', { context });
    });

    // Handle live editing updates (not persisted)
    // Client sends debounced updates while typing
    // Server broadcasts to other clients in the room (not to sender)
    socket.on('comment:editing', ({ context, commentId, comment }) => {
      if (!context || !commentId || comment === undefined) {
        socket.emit('error', { message: 'context, commentId, and comment are required' });
        return;
      }

      // Broadcast to all other clients in the room (not to sender)
      // Use context-specific event name so clients can register targeted listeners
      socket.to(context).emit(`comment:editing:${context}`, {
        commentId,
        comment,
        socketId: socket.id
      });
    });

    // Handle editing cancellation
    // Client sends cancel when user clicks Cancel or navigates away
    // Server broadcasts to other clients (not to sender)
    // Clients revert to their own remembered original state
    socket.on('comment:editing:cancel', ({ context, commentId }) => {
      if (!context || !commentId) {
        socket.emit('error', { message: 'context and commentId are required' });
        return;
      }

      // Broadcast to all other clients in the room (not to sender)
      // Use context-specific event name so clients can register targeted listeners
      socket.to(context).emit(`comment:editing:cancel:${context}`, {
        commentId,
        socketId: socket.id
      });
    });

    // Handle creating new comment
    // Client sends create request
    // Server immediately broadcasts to all clients (including sender)
    // Server persists to ArangoDB asynchronously (fire-and-forget)
    socket.on('comment:create', async ({ context, viewname, comment }) => {
      if (!context || !viewname || !comment) {
        socket.emit('error', { message: 'context, viewname, and comment are required' });
        return;
      }

      try {
        const color = getViewnameColor(viewname);

        // Create the comment data
        const commentData = await createComment({
          context,
          viewname,
          comment,
          color
        });

        // Immediately broadcast to all clients in the room (including sender)
        // Use context-specific event name so clients can register targeted listeners
        io.to(context).emit(`comment:created:${context}`, commentData);

        // Note: Persistence happens in createComment above
        // No need to wait for confirmation - fire-and-forget pattern
      } catch (error) {
        console.error('Error creating comment:', error);
        socket.emit('error', { message: 'Failed to create comment' });
      }
    });

    // Handle saving comment
    // Client sends save request with final text
    // Server immediately broadcasts updated comment to all clients (including sender)
    // Server persists to ArangoDB asynchronously (fire-and-forget)
    socket.on('comment:save', async ({ context, id, comment }) => {
      if (!context || !id || !comment) {
        socket.emit('error', { message: 'context, id, and comment are required' });
        return;
      }

      try {
        // Update the comment in ArangoDB
        const commentData = await updateComment(id, comment);

        // First, send cancel to clear editing state on other clients
        socket.to(context).emit(`comment:editing:cancel:${context}`, {
          commentId: id,
          socketId: socket.id
        });

        // Then immediately broadcast updated comment to all clients (including sender)
        // Use context-specific event name so clients can register targeted listeners
        io.to(context).emit(`comment:updated:${context}`, commentData);

        // Note: Persistence happens in updateComment above
        // No need to wait for additional confirmation - fire-and-forget pattern
      } catch (error) {
        console.error('Error updating comment:', error);
        socket.emit('error', { message: 'Failed to update comment' });
      }
    });

    // Handle disconnection
    socket.on('disconnect', () => {
      console.log(`Client disconnected: ${socket.id}`);
    });
  });
};
