using System.Text.Json;
using frontend_blazor.Models;
using Microsoft.JSInterop;

namespace frontend_blazor.Services;

public class SocketIOServiceJS : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly string _serverUrl;
    private readonly string _path;
    private readonly HashSet<string> _activeContexts = new();
    private bool _isConnected = false;

    public SocketIOServiceJS(
        IJSRuntime jsRuntime,
        string serverUrl,
        string path = "/social-comments/socket.io"
    )
    {
        _jsRuntime = jsRuntime;
        _serverUrl = serverUrl;
        _path = path;
        Console.WriteLine($"SocketIOServiceJS: Initializing with URL: {serverUrl}, Path: {path}");
    }

    public virtual async Task<bool> ConnectAsync()
    {
        if (_isConnected)
        {
            Console.WriteLine("SocketIOServiceJS: Already connected");
            return true;
        }

        Console.WriteLine("SocketIOServiceJS: Attempting to connect...");
        try
        {
            var result = await _jsRuntime.InvokeAsync<bool>(
                "socketIOInterop.connect",
                _serverUrl,
                _path
            );

            // Give it a moment to establish connection
            await Task.Delay(500);

            _isConnected = await _jsRuntime.InvokeAsync<bool>("socketIOInterop.isConnected");
            Console.WriteLine($"SocketIOServiceJS: Connection result: {_isConnected}");
            return _isConnected;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SocketIOServiceJS: Connection error: {ex.Message}");
            return false;
        }
    }

    public virtual async Task DisconnectAsync()
    {
        await _jsRuntime.InvokeVoidAsync("socketIOInterop.disconnect");
        _isConnected = false;
    }

    public virtual async Task<List<SocialComment>> LoadCommentsAsync(string context)
    {
        // This would typically fetch from server via Socket.IO or HTTP
        // For now, return empty list (can be overridden in tests)
        return new List<SocialComment>();
    }

    public async Task<bool> IsConnectedAsync()
    {
        try
        {
            _isConnected = await _jsRuntime.InvokeAsync<bool>("socketIOInterop.isConnected");
            return _isConnected;
        }
        catch
        {
            return false;
        }
    }

    public async Task RegisterContextAsync(string context)
    {
        if (!_activeContexts.Contains(context))
        {
            Console.WriteLine($"SocketIOServiceJS: Registering context: {context}");

            // Ensure we're connected
            if (!_isConnected)
            {
                await ConnectAsync();
            }

            if (_isConnected)
            {
                await _jsRuntime.InvokeVoidAsync(
                    "socketIOInterop.emit",
                    "register:context",
                    context
                );
                _activeContexts.Add(context);
                Console.WriteLine(
                    $"SocketIOServiceJS: Context registered. Active contexts: {string.Join(", ", _activeContexts)}"
                );
            }
            else
            {
                Console.WriteLine($"SocketIOServiceJS: Failed to register context - not connected");
            }
        }
    }

    public async Task UnregisterContextAsync(string context)
    {
        if (_activeContexts.Contains(context))
        {
            await _jsRuntime.InvokeVoidAsync("socketIOInterop.emit", "unregister:context", context);
            _activeContexts.Remove(context);
            Console.WriteLine($"SocketIOServiceJS: Unregistered context: {context}");
        }
    }

    public virtual async Task CreateCommentAsync(string context, string viewname, string comment)
    {
        var data = new
        {
            context,
            viewname,
            comment,
        };
        await _jsRuntime.InvokeVoidAsync("socketIOInterop.emit", "comment:create", data);
    }

    public virtual async Task UpdateCommentAsync(string commentId, string comment)
    {
        // Alias for SaveCommentAsync for test compatibility
        await SaveCommentAsync("", commentId, comment);
    }

    public virtual async Task SaveCommentAsync(string context, string id, string comment)
    {
        var data = new
        {
            context,
            id,
            comment,
        };
        await _jsRuntime.InvokeVoidAsync("socketIOInterop.emit", "comment:save", data);
    }

    public virtual async Task NotifyEditingAsync(string context, string commentId, string comment)
    {
        // Alias for SendEditingUpdateAsync for test compatibility
        await SendEditingUpdateAsync(context, commentId, comment);
    }

    public virtual async Task SendEditingUpdateAsync(
        string context,
        string commentId,
        string comment
    )
    {
        var data = new
        {
            context,
            commentId,
            comment,
        };
        await _jsRuntime.InvokeVoidAsync("socketIOInterop.emit", "comment:editing", data);
    }

    public virtual async Task CancelEditingAsync(string context, string commentId)
    {
        var data = new { context, commentId };
        await _jsRuntime.InvokeVoidAsync("socketIOInterop.emit", "comment:editing:cancel", data);
    }

    public virtual async Task RegisterEventHandlersAsync<T>(
        string context,
        DotNetObjectReference<T> componentReference
    )
        where T : class
    {
        Console.WriteLine($"SocketIOServiceJS: Registering event handlers for {context}");
        try
        {
            await _jsRuntime.InvokeVoidAsync(
                "socketIOInterop.on",
                $"comment:created:{context}",
                componentReference,
                "OnCommentCreatedFromJS"
            );
            await _jsRuntime.InvokeVoidAsync(
                "socketIOInterop.on",
                $"comment:updated:{context}",
                componentReference,
                "OnCommentUpdatedFromJS"
            );
            await _jsRuntime.InvokeVoidAsync(
                "socketIOInterop.on",
                $"comment:editing:{context}",
                componentReference,
                "OnCommentEditingFromJS"
            );
            await _jsRuntime.InvokeVoidAsync(
                "socketIOInterop.on",
                $"comment:editing:cancel:{context}",
                componentReference,
                "OnCommentEditingCancelFromJS"
            );
            Console.WriteLine($"SocketIOServiceJS: Event handlers registered for {context}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"SocketIOServiceJS: Failed to register event handlers: {ex.Message}"
            );
            throw;
        }
    }

    public virtual async Task UnregisterEventHandlersAsync(string context)
    {
        Console.WriteLine($"SocketIOServiceJS: Unregistering event handlers for {context}");
        try
        {
            await _jsRuntime.InvokeVoidAsync("socketIOInterop.off", $"comment:created:{context}");
            await _jsRuntime.InvokeVoidAsync("socketIOInterop.off", $"comment:updated:{context}");
            await _jsRuntime.InvokeVoidAsync("socketIOInterop.off", $"comment:editing:{context}");
            await _jsRuntime.InvokeVoidAsync(
                "socketIOInterop.off",
                $"comment:editing:cancel:{context}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"SocketIOServiceJS: Failed to unregister event handlers: {ex.Message}"
            );
        }
    }

    // Legacy methods - kept for backward compatibility but not used
    public void OnCommentCreated(string context, Action<SocialComment> handler) { }

    public void OnCommentUpdated(string context, Action<SocialComment> handler) { }

    public void OnCommentEditing(string context, Action<CommentEditingData> handler) { }

    public void OnCommentEditingCancel(string context, Action<CommentEditingCancelData> handler) { }

    public void OffCommentCreated(string context) { }

    public void OffCommentUpdated(string context) { }

    public void OffCommentEditing(string context) { }

    public void OffCommentEditingCancel(string context) { }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("socketIOInterop.disconnect");
        }
        catch
        {
            // Ignore errors during disposal
        }
    }
}
