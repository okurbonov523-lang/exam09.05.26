using Dapper;
using Domain;

namespace Infrastructure.DataContext;

public class TimeTableService
{
    DataContext dataContext = new();
    public async Task<List<TimeTable>> GetAllTimeTableAsync(int groupId)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<TimeTable>("select * from timetable where groupid = @groupid", new { groupId });
        return result.ToList();
    }

    public async Task<bool> CreateAsync(TimeTable timeTable)
    {
        
        using var connection = dataContext.GetConnection();
        connection.Open();
        var exist = await connection.QuerySingleOrDefaultAsync<int?>("select id from timetable where groupid = @groupid and dayofweek = @dayofweek", timeTable);
        if(exist !=null) return false;
        if(timeTable.FromTime >= timeTable.ToTime) return false;
        await connection.ExecuteAsync("insert into timetable(dayofweek, fromtime, totime, createddate, updateddate, groupid) values(@Dayofweek, @Fromtime, @ToTime, NOW(), @UpdatedDate, @GroupId)", timeTable);
        return true;
    }

    public async Task<bool> UpdateAsync(int id, TimeTable timeTable)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("update timetable set dayofweek = @DayOfWeek, FromTime = @FromTime, ToTime = @ToTime, CreateddDate = NOW(), UpdatedDate = @UpdateddAt, GroupId= @GroupId where id = @id", timeTable);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("delete from timetable where id = @id", new{id});
        return true;
    }
}
