using Domain;
using Infrastructure.DataContext;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentController
{
    private readonly StudentService studentService = new();

    [HttpGet]
    public async Task<List<Students>> GetAllAsycn()
    {
        return await studentService.GetAllStudentsAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Students> GetByIdAsycn(int id)
    {
        return await studentService.GetByIdStudentAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsycn(Students students)
    {
        return await studentService.CreateStudentAsync(students);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsycn(int id, Students students)
    {
        return await studentService.UpdateStudentAsync(id, students);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsycn(int id)
    {
        return await studentService.DeleteStudentsAsync(id);
    }
    
}
