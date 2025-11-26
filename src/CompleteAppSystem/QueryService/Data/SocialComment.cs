namespace QueryService.Data;

public class SocialComment
{
    public string? Id { get; set; }
    public required string Context { get; set; }
    public required string Viewname { get; set; }
    public required string Comment { get; set; }
    public required string Color { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
