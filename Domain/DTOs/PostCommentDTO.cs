public class PostCommentDTO
{
    public int PostId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; }
    public int LikesCount { get; set; }
    public int CommentCount { get; set; }
}
