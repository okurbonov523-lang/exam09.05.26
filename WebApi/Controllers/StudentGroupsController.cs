using Domain;
using Infrastructure.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/studentgroups/")]
public class StudentGroupsController
{
    private readonly StudentGroupService studentGroupService = new();
    [HttpGet]
    public async Task<List<StudenGroups>> GetAllAsync()
    {
        return await studentGroupService.GetAllStudentsGroupAsync();
    }

    [HttpPost("{studentId:int}")]
    public async Task<bool> CreateAsync(StudenGroups studenGroups)
    {
        return await studentGroupService.CreatedAsync(studenGroups);
    }

    [HttpDelete("{groupId:int}/{studentId:int}")]
    public async Task<bool> DeleteAsync(int groupId, int studentId)
    {
        return await studentGroupService.DeleteAsync(groupId, studentId);
    }
}
