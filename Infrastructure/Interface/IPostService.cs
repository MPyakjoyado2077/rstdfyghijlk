using Domain.Entities;

namespace Infrastructure.Interface;

public interface IPostService
{
    Task<List<PostLikeDTO>> GetTop5Post();
    Task<int> CreatePostAsync(Post Ppost);
    Task<List<Post>> GetAllPostAsync();
    Task<Post> GetPostByIdAsync(int id);
    Task<int> UpdatePostAsync(Post post);
    Task<int> DeletePostAsync(int id);
    Task<List<PostCommentDTO>> GetPostComment3Comment();
}
