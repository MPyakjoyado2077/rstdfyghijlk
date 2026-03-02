namespace Infrastructure.Service;

using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;
using Npgsql;

public class UserService : IUserService
{
    private readonly DataContext connection = new();

    public async Task<int> CreateUserAsync(Users users)
    {
        var con = connection.GetConnection();
        var cmd =
            @$"INSERT INTO Users (UserId, Username, Email, FullName, RegistrationDate)
VALUES (@UserId, @Username, @Email, @FullName, @RegistrationDate)";
        int result = await con.ExecuteAsync(cmd, new Users());
        return result;
    }

    public async Task<int> DeleteUserAsync(int id)
    {
        var con = connection.GetConnection();
        var cmd = @$"delete from Users Where UserId=@UserId";
        int result = await con.ExecuteAsync(cmd, new { id });
        return result;
    }

    public async Task<List<Users>> GetAllUsersAsync()
    {
        var con = connection.GetConnection();
        var cmd = @$"select * from Users";
        var results = await con.QueryAsync<Users>(cmd);
        return results.ToList();
    }

    public async Task<List<Users>> GetAllUsersByRegDateAsync()
    {
        var con = connection.GetConnection();
        var cmd = @$"select * from Users Order by registrationDate";
        var results = await con.QueryAsync<Users>(cmd);
        return results.ToList();
    }

    public async Task<UserPostDTO> GetPostUserLikeByIdAsync(int userId)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"SELECT p.PostId, p.Content,
       p.LikesCount,
       COUNT(DISTINCT c.CommentId) AS Comments
FROM Posts p
LEFT JOIN Likes l ON p.PostId = l.PostId
LEFT JOIN Comments c ON p.PostId = c.PostId
WHERE p.UserId = 7
GROUP BY p.PostId;";
        var result = await con.QueryFirstOrDefaultAsync<UserPostDTO>(cmd);
        return result;
    }

    public async Task<Users> GetUserByIdAsync(int id)
    {
        var con = connection.GetConnection();
        var cmd = @$"select * from Users Where UserId=@UserId";
        var result = await con.QueryFirstAsync<Users>(cmd);
        return result;
    }

    public async Task<int> UpdateUserAsync(Users users)
    {
        var con = connection.GetConnection();
        var cmd =
            @$"update Users Set Username=@Username, Email=@Email, FullName=@FullName, RegistrationDate=@RegistrationDate Where UserId=@UserId";
        int result = await con.ExecuteAsync(cmd, users);
        return result;
    }
}
