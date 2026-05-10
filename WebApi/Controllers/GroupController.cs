using Domain;
using Infrastructure.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupController
{
    private readonly GroupsService groupsService = new();

    [HttpGet]
    public async Task<List<Groups>> GetAllAsync()
    {
        return await groupsService.GetAllGroupsAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Groups?> GetByIdAsync(int id)
    {
        return await groupsService.GetByIdGroupsAsycn(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(Groups groups)
    {
        return await groupsService.CreateGroupsAsync(groups);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, Groups groups)
    {
        return await groupsService.UpdateGroupsAsync(id, groups);
    }
    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsycn(int id)
    {
        return await groupsService.DeleteGroupAsync(id);
    }
}
