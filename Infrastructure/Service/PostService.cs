namespace Infrastructure.Service;

using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;
using Npgsql;

public class PostService : IPostService
{
    private readonly DataContext connection = new();

    public async Task<int> CreatePostAsync(Post post)
    {
        var con = connection.GetConnection();
        var cmd =
            @$"INSERT INTO Posts (PostId,UserId,Context,CreationDate,LikesCount)
VALUES (@PostId,@UserId,@Context,@CreationDate,@LikesCount)";
        int result = await con.ExecuteAsync(cmd, new Post());
        return result;
    }

    public async Task<int> DeletePostAsync(int id)
    {
        var con = connection.GetConnection();
        var cmd = @$"delete from Posts Where PostId=@PostId";
        int result = await con.ExecuteAsync(cmd, new { id });
        return result;
    }

    public async Task<List<Post>> GetAllPostAsync()
    {
        var con = connection.GetConnection();
        var cmd = @$"select * from Posts";
        var results = await con.QueryAsync<Post>(cmd);
        return results.ToList();
    }

    public async Task<Post> GetPostByIdAsync(int id)
    {
        var con = connection.GetConnection();
        var cmd = @$"select * from Posts Where PostId=@PostId";
        var result = await con.QueryFirstAsync<Post>(cmd);
        return result;
    }

    public async Task<List<PostCommentDTO>> GetPostComment3Comment()
    {
        var con = connection.GetConnection();
        var cmd =
            @$"SELECT p.*, COUNT(c.CommentId) AS CommentCount
FROM Posts p
JOIN Comments c ON p.PostId = c.PostId
GROUP BY p.PostId
HAVING COUNT(c.CommentId) > 1;";
        var results = await con.QueryAsync<PostCommentDTO>(cmd);
        return results.ToList();
    }

    public async Task<List<PostLikeDTO>> GetTop5Post()
    {
        var con = connection.GetConnection();
        var cmd =
            @$"SELECT p.PostId, p.Content,
       p.Likescount,
       COUNT(DISTINCT c.CommentId) AS Comments
FROM Posts p
LEFT JOIN Likes l ON p.PostId = l.PostId
LEFT JOIN Comments c ON p.PostId = c.PostId
GROUP BY p.PostId
ORDER BY Likescount DESC, Comments DESC
LIMIT 5;";
        var results = await con.QueryAsync<PostLikeDTO>(cmd);
        return results.ToList();
    }

    public async Task<int> UpdatePostAsync(Post post)
    {
        var con = connection.GetConnection();
        var cmd =
            @$"update Posts Set UserId=@UserId,Context=@Context,CreationDate=@CreationDate,LikesCount=@LikesCount  Where PostId=@PostId";
        int result = await con.ExecuteAsync(cmd, post);
        return result;
    }
}
