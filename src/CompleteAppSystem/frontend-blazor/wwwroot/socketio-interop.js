// Socket.IO JavaScript interop for Blazor
window.socketIOInterop = {
    socket: null,
    dotNetHelper: null,

    connect: function(url, path) {
        console.log(`socketIOInterop: Connecting to ${url} with path ${path}`);

        if (this.socket && this.socket.connected) {
            console.log('socketIOInterop: Already connected');
            return true;
        }

        try {
            this.socket = io(url, {
                path: path,
                transports: ['websocket', 'polling']
            });

            this.socket.on('connect', () => {
                console.log('socketIOInterop: Connected! Socket ID:', this.socket.id);
            });

            this.socket.on('disconnect', (reason) => {
                console.log('socketIOInterop: Disconnected:', reason);
            });

            this.socket.on('error', (error) => {
                console.error('socketIOInterop: Error:', error);
            });

            return true;
        } catch (error) {
            console.error('socketIOInterop: Failed to connect:', error);
            return false;
        }
    },

    isConnected: function() {
        return this.socket && this.socket.connected;
    },

    emit: function(eventName, data) {
        if (this.socket && this.socket.connected) {
            this.socket.emit(eventName, data);
            return true;
        }
        console.warn(`socketIOInterop: Cannot emit ${eventName} - not connected`);
        return false;
    },

    on: function(eventName, dotNetHelper, methodName) {
        if (!this.socket) {
            console.warn(`socketIOInterop: Cannot register ${eventName} - socket not initialized`);
            return;
        }

        this.socket.on(eventName, (data) => {
            console.log(`socketIOInterop: Received ${eventName}:`, data);
            // Invoke the .NET method with the data
            dotNetHelper.invokeMethodAsync(methodName, data)
                .catch(err => console.error(`Error invoking ${methodName}:`, err));
        });

        console.log(`socketIOInterop: Registered listener for ${eventName}`);
    },

    off: function(eventName) {
        if (this.socket) {
            this.socket.off(eventName);
        }
    },

    disconnect: function() {
        if (this.socket) {
            this.socket.disconnect();
            this.socket = null;
        }
    }
};
