using Dapper;
using Domain.Entities;
using Infrastructure.Interface;
using Infrastructure.Datacontext;

namespace Infrastructure.Service;

public class CommentService : ICommentService
{
    private readonly DataContext contaxt = new();

    public async Task<int> AddCommentAsync(Comment comment)
    {
        using var connection = contaxt.GetConnection();
        var cmd =
            @"insert into Comments(UserId , PostId , Content , CreationDate)
                    values(@UserId , @PostId , @Content , @CreationDate)";

        var answer = await connection.ExecuteAsync(cmd, comment);
        return answer;
    }

    public async Task<int> DeleteCommentAsync(int id)
    {
        using var connection = contaxt.GetConnection();
        var cmd = @"delete from Comments where CommentId = @id";
        var answer = await connection.ExecuteAsync(cmd, new { id });

        return answer;
    }

    public async Task<List<Comment>> GetCommentsByPostIdAsync(int postId)
    {
        using var connection = contaxt.GetConnection();
        var cmd = @"select * from Comments where PostId = @PostId";

        var comments = await connection.QueryAsync<Comment>(cmd);
        return comments.ToList();
    }
}
