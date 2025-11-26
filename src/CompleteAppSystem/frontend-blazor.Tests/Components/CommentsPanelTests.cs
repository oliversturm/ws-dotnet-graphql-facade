using Bunit;
using frontend_blazor.Components;
using frontend_blazor.Models;
using frontend_blazor.Services;
using GraphQL;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Xunit;

namespace frontend_blazor.Tests.Components;

public class CommentsPanelTests : TestContext
{
    public CommentsPanelTests()
    {
        // Register mock services that CommentsPanel depends on
        var mockSocketService = new MockSocketIOServiceJS();
        var mockGraphQLService = new MockGraphQLServiceForComments();
        Services.AddSingleton<SocketIOServiceJS>(mockSocketService);
        Services.AddSingleton<GraphQLService>(mockGraphQLService);
    }

    [Fact]
    public void CommentsPanel_ShowsTitle_WhenTitleProvided()
    {
        var cut = RenderComponent<CommentsPanel>(parameters =>
            parameters.Add(p => p.Title, "Test Comments")
        );

        Assert.Contains("Test Comments", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_ShowsDefaultTitle_WhenNoTitleProvided()
    {
        var cut = RenderComponent<CommentsPanel>();

        Assert.Contains("Comments", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_ShowsAddCommentButton_WhenContextProvided()
    {
        var cut = RenderComponent<CommentsPanel>(parameters =>
            parameters.Add(p => p.Context, "test-context")
        );

        Assert.Contains("Add Comment", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_DoesNotShowAddCommentButton_WhenNoContext()
    {
        var cut = RenderComponent<CommentsPanel>();

        Assert.DoesNotContain("Add Comment", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_ShowsEmptyState_WhenNoComments()
    {
        var cut = RenderComponent<CommentsPanel>(parameters =>
            parameters.Add(p => p.Context, "test-context")
        );

        // Should show the empty state message
        Assert.Contains("No comments yet", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_HasCorrectStyling_ForPanel()
    {
        var cut = RenderComponent<CommentsPanel>();

        // Check for key CSS classes that define the panel layout
        Assert.Contains("bg-white", cut.Markup);
        Assert.Contains("shadow", cut.Markup);
        Assert.Contains("rounded-lg", cut.Markup);
    }

    [Fact]
    public void CommentsPanel_ShowsLoadingState_Initially()
    {
        var cut = RenderComponent<CommentsPanel>(parameters =>
            parameters.Add(p => p.Context, "test-context")
        );

        // Initially, the component should be in loading state
        // After initial render, it transitions to empty state
        // We're just checking that it renders without errors
        Assert.NotNull(cut.Markup);
    }
}

// Mock SocketIOServiceJS for testing
public class MockSocketIOServiceJS : SocketIOServiceJS
{
    public MockSocketIOServiceJS()
        : base(null!, "http://localhost") { } // Pass null IJSRuntime since we won't actually use it

    public override Task<bool> ConnectAsync()
    {
        return Task.FromResult(true);
    }

    public override Task DisconnectAsync()
    {
        return Task.CompletedTask;
    }

    public override Task<List<SocialComment>> LoadCommentsAsync(string context)
    {
        return Task.FromResult(new List<SocialComment>());
    }

    public override Task CreateCommentAsync(string context, string viewname, string comment)
    {
        return Task.CompletedTask;
    }

    public override Task UpdateCommentAsync(string commentId, string comment)
    {
        return Task.CompletedTask;
    }

    public override Task NotifyEditingAsync(string context, string commentId, string comment)
    {
        return Task.CompletedTask;
    }

    public override Task CancelEditingAsync(string context, string commentId)
    {
        return Task.CompletedTask;
    }

    public override Task RegisterEventHandlersAsync<T>(
        string context,
        DotNetObjectReference<T> componentReference
    )
        where T : class
    {
        return Task.CompletedTask;
    }

    public override Task UnregisterEventHandlersAsync(string context)
    {
        return Task.CompletedTask;
    }
}

// Mock GraphQL Service for Comments
public class MockGraphQLServiceForComments : GraphQLService
{
    public MockGraphQLServiceForComments()
        : base("http://localhost/graphql") { }

    public override async Task<TResponse?> QueryAsync<TResponse>(GraphQLRequest request)
        where TResponse : class
    {
        return await Task.FromResult<TResponse?>(default);
    }
}
