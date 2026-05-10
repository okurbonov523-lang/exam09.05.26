using System.Net.Http.Headers;
using Dapper;
using Domain;

namespace Infrastructure.DataContext;

public class ProgressBookService
{
    DataContext dataContext = new();
    public async Task<bool> CreateAsync(ProgressBook progressBook)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        if(progressBook.Grade<1 || progressBook.Grade > 5)
        {
            return false;
        }
        if(progressBook.LateMinutes >=0 || progressBook.LateMinutes <= 120)
        {
            return false;
        }
        var hasTimetable = await connection.QuerySingleOrDefaultAsync<int?>("select id from timetable where groupid = @GroupId", progressBook);
        if (hasTimetable == null) return false;
        var studentExists = await connection.QuerySingleOrDefaultAsync<int?>("select id from students where id = @StudentId", progressBook);
        if (studentExists == null) return false;
        await connection.ExecuteAsync("insert into progressbook(grade, studentid, isattended, date, groupid, notes, lateminutes) values(@Grade, @studentId, @IsAttended, @date, @GroupId, @Notes, @LateMinutes)", progressBook);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, ProgressBook progressBook)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("update progressbook set grade = @grade, studentid = @studentId, IsAttended = @IsAttended, date = @date, groupid = @GroupId, notes = @Notes, lateminutes = @Lateminutes", progressBook);
        return true;
    }

    public async Task<List<ProgressBook>> GetByStudent(int studentId)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<ProgressBook>("select * from progressbook where studentid = @studentid", new { studentId });
        return result.ToList();
    }

    public async Task<List<ProgressBook>> GetByGroupAsync(int groupId)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<ProgressBook>("select * from progressbook where groupid = @groupid", new { groupId });
        return result.ToList();
    }

    public async Task<double> GetAverageGradeAsync(int studentId)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        return await connection.QueryFirstOrDefaultAsync<double>("select avg(grade) from progressbook where studentid = @studentId", new{studentId});
    }
}
