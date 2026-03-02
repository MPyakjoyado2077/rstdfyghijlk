namespace Domain.Entities;

public class Post
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string Context { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; }
    public int LikesCount { get; set; }
}
