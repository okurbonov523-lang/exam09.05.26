using Domain;
using Infrastructure.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/progressbook")]
public class ProgressBookController
{
    private readonly ProgressBookService progressBookService = new();

    [HttpPost]
    public async Task<bool> CreateAsync(ProgressBook progressBook)
    {
        return await progressBookService.CreateAsync(progressBook);
    }
    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsycn(int id, ProgressBook progressBook)
    {
        return await progressBookService.UpdateAsync(id, progressBook);
    }
    [HttpGet("/students/{studentid:int}/progressbook")]
    public async Task<List<ProgressBook>> GetByStudentAsync(int studentId)
    {
     return await progressBookService.GetByStudent(studentId);   
    }
    [HttpGet("/groups/{groupid:int}/progressbook")]
    public async Task<List<ProgressBook>> GetByGroupAsync(int groupid)
    {
        return await progressBookService.GetByGroupAsync(groupid);
    }
    [HttpGet("/students/{studentId:int}/average-grade")]
    public async Task<double> GetAvgGradeAsync(int studentid)
    {
        return await progressBookService.GetAverageGradeAsync(studentid);
    }
}
