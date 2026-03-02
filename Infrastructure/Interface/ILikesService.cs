using Domain.Entities;

namespace Infrastructure.Interface;

public interface ILikesService
{
    Task<int> AddLikeAsync(Likes likes, int postid);
    Task<List<Likes>> GetLikesByPostIdAsync(int postId);
    Task<int> DeleteLikeAsync(int id, int PostId);
    Task<int> GetLikeCountByPostId(int postId);
    
}
