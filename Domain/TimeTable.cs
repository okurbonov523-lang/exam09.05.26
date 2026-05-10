namespace Domain;

public class TimeTable
{
    public int Id { get; set; }
    public int DayOfWeek { get; set; }
    public TimeOnly FromTime { get; set; }
    public TimeOnly ToTime { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public int GroupId { get; set; }
}
