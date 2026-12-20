

namespace ShiftWise.Api.Models;

public class Shift
{
    public Guid Id {get; set;}
    public required string UserId {get; set;}
    public Guid EmployerId {get; set;}
    public DateOnly Date {get; set;}
    public TimeOnly StartTime {get; set;}
    public TimeOnly EndTime {get; set;}
    public int BreakMinutes{get; set;}
    public required decimal HourlyRateSnapshot {get; set;}

    public required User User {get; set;}
    public required Employer Employer {get; set;}
}