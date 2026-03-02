namespace Infrastructure.Service;

using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;
using Npgsql;

public class LikeService : ILikesService
{
    private readonly DataContext connection = new();

    public async Task<int> AddLikeAsync(Likes likes, int postid)
    {
        using var con = connection.GetConnection();

        var cmd =
            @"INSERT INTO Likes (UserId, PostId, LikeDate)
                VALUES (@UserId, @PostId, @LikeDate)";
        int result = await con.ExecuteAsync(cmd, likes);
        return result;
        int result1 = await con.ExecuteAsync(
            @"update Posts 
            set LikesCount = LikesCount + 1
            WHERE PostId=@PostId",
            new { postid }
        );
    }

    public async Task<List<Likes>> GetLikesByPostIdAsync(int postId)
    {
        using var con = connection.GetConnection();
        var cmd =
            @"select p.Context,l.LikesCount from Posts p
        join Likes l on l.PostId=p.PostId";

        var result = await con.QueryAsync<Likes>(cmd, new { postId });
        return result.ToList();
    }

    public async Task<int> DeleteLikeAsync(int id, int PostId)
    {
        using var con = connection.GetConnection();
        var cmd = @"delete from Likes where id =@id";

        int result = await con.ExecuteAsync(cmd, new { id });
        return result;

        int result1 = await con.ExecuteAsync(
            @"update Posts 
            set LikesCount = LikesCount - 1
            WHERE PostId=@PostId",
            new { PostId }
        );
    }

    public async Task<int> GetLikeCountByPostId(int postId)
    {
        using var con = connection.GetConnection();
        var cmd = @$"SELECT LikeCount FROM Posts WHERE PostId = @postId";
        int result = await con.QueryFirstOrDefaultAsync(cmd, new { postId });
        return result;
    }
}
