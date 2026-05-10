using Domain;
using Dapper;
using System.Reflection.Metadata;
namespace Infrastructure.DataContext;


public class StudentService
{
    DataContext dataContext = new();

    public async Task<List<Students>> GetAllStudentsAsync()
    {
        using var connection = dataContext.GetConnection();
        connection.Open();
        var result = await connection.QueryAsync<Students>("select * from students");
        return result.ToList();
    }

    public async Task<Students?> GetByIdStudentAsync(int id)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return null;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        return await connection.QuerySingleOrDefaultAsync<Students>("select * from students where id = @id", new { id });
    }

    public async Task<bool> CreateStudentAsync(Students students)
    {
        if (string.IsNullOrWhiteSpace(students.FirstName))
        {
            System.Console.WriteLine("FirstName can not be empty!");
            return false;
        }
        if (string.IsNullOrWhiteSpace(students.LastName))
        {
            System.Console.WriteLine("LastName can not be empty!");
            return false;
        }
        if (string.IsNullOrWhiteSpace(students.Phone))
        {
            System.Console.WriteLine("Phone can not be empty!");
            return false;
        }
        if (string.IsNullOrWhiteSpace(students.Email))
        {
            System.Console.WriteLine("Email can not be empty!");
            return false;
        }
        if (!char.IsUpper(students.FirstName[0]))
        {
            System.Console.WriteLine("FirstName must start with Big Letter!");
            return false;
        }
        if (!char.IsUpper(students.LastName[0]))
        {
            System.Console.WriteLine("LastName must start with Big Letter!");
            return false;
        }
        if (!long.TryParse(students.Phone, out _))
        {
            System.Console.WriteLine("Phone number can not be Letter");
            return false;
        }
        if (students.Phone.Length < 9)
        {
            System.Console.WriteLine("Phone number can not be less than 9!");
            return false;
        }
        if (!students.Email.Contains('@'))
        {
            System.Console.WriteLine("Email must contain @!");
            return false;
        }

        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("insert into students(FirstName, LastName, Phone, Email, CreatedDate) values(@FirstName, @LastName, @Phone, @Email, NOW())", students);
        return true;
    }

    public async Task<bool> UpdateStudentAsync(int id, Students students)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return false;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        students.Id = id;
        await connection.ExecuteAsync("update students set FirstName = @FirstName, LastName = @LastName, Phone = @Phone, Email = @Email, CreatedDate = NOW() where id = @Id", students);
        return true;
    }

    public async Task<bool> DeleteStudentsAsync(int id)
    {
        if (id <= 0)
        {
            System.Console.WriteLine("id must be more than 0!");
            return false;
        }
        using var connection = dataContext.GetConnection();
        connection.Open();
        await connection.ExecuteAsync("delete from students where id = @id", new { id });
        return true;
    }
}
