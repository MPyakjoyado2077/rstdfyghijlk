public class UserPostDTO
{
    public int PostId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int LikeCount { get; set; }
    public int CountComment { get; set; }
}
