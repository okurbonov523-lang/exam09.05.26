using Dapper;
using Domain;

namespace Infrastructure.DataContext;

public class StudentGroupService
{
    DataContext dataContext = new();
    public async Task<List<StudenGroups>> GetAllStudentsGroupAsync()
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<StudenGroups>("select * from studentGroups");
        return result.ToList();
    }
    public async Task<bool> CreatedAsync(StudenGroups studentGroups)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var exist = await connection.QuerySingleOrDefaultAsync<int?>("select id from studentgroups where StudentId = @StudentId and GroupId = @GroupId", studentGroups);
        if (exist != null)
            return false;

        await connection.ExecuteAsync("insert into studentgroups(StudentId, GroupId, JoinedDate) values(@StudentId, @GroupId, NOW())", studentGroups);
        return true;
    }

    public async Task<bool> DeleteAsync(int groupId, int studentId)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("delete from studentgroups where StudentId = @StudentId and GroupId = @GroupId", new { StudentId = studentId, GroupId = groupId });
        return true;
    }
}
