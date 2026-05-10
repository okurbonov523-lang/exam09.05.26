using Domain;
using Infrastructure.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("(api/timetable/)")]
public class TimeTableController
{
    private readonly TimeTableService timeTableService = new();

    [HttpGet("/api/groups/{groupId}/timetable")]
    public async Task<List<TimeTable>> GetAllAsync(int groupId)
    {
        return await timeTableService.GetAllTimeTableAsync(groupId);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(TimeTable timeTable)
    {
        return await timeTableService.CreateAsync(timeTable);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id,TimeTable timeTable)
    {
        return await timeTableService.UpdateAsync(id, timeTable);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await timeTableService.DeleteAsync(id);
    }
}
