public class PostLikeDTO
{
    public int PostId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int LikesCount { get; set; }
    public int Comments { get; set; }
}
