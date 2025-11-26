namespace frontend_blazor.Models;

public class SocialComment
{
    public string Id { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;
    public string Viewname { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class SocialCommentsResponse
{
    public List<SocialComment>? SocialCommentsByContext { get; set; }
}

public class CommentEditingData
{
    public string CommentId { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
}

public class CommentEditingCancelData
{
    public string CommentId { get; set; } = string.Empty;
}
