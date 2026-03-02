namespace Domain.Entities;

public class Comment
{
    public int CommentId { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public string Context { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; }
}
