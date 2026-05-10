using System.Text.RegularExpressions;
using Dapper;
using Domain;

namespace Infrastructure.DataContext;

public class GroupsService
{
    DataContext dataContext = new();
    public async Task<List<Groups>> GetAllGroupsAsync()
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<Groups>("select * from groups");
        return result.ToList();
    }

    public async Task<Groups?> GetByIdGroupsAsycn(int id)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return null;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        return await connection.QuerySingleOrDefaultAsync<Groups>("select * from groups where id = @id", new { id });
    }
    public async Task<bool> CreateGroupsAsync(Groups groups)
    {
        if (string.IsNullOrWhiteSpace(groups.Name))
        {
            System.Console.WriteLine("Name can not be empty!");
            return false;
        }
        if (groups.StartDate >= groups.EndDate)
        {
            System.Console.WriteLine("StartDate must be before EndDate!");
            return false;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("insert into groups(Name, StartDate, EndDate, CreatedDate) Values(@Name, @StartDate, @EndDate, NOW())", groups);
        return true;
    }

    public async Task<bool> UpdateGroupsAsync(int id, Groups groups)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return false;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        groups.Id = id;
        await connection.ExecuteAsync("update groups set Name = @Name, StartDate = @StartDate, EndDate = @EndDate, CreatedDate = NOW() where id = @id", groups);
        return true;
    }
    public async Task<bool> DeleteGroupAsync(int id)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return false;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("delete from groups where id = @id", new { id });
        return true;
    }
    
}
