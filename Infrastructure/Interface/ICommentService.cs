using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICommentService
{
    Task<int> AddCommentAsync(Comment comment);
    Task<int> DeleteCommentAsync(int id);
    Task<List<Comment>> GetCommentsByPostIdAsync(int postId);
}
