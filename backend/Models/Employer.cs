

namespace ShiftWise.Api.Models;

public class Employer
{
    public Guid Id {get; set;}
    public required string UserId {get; set;}
    public required string Name {get; set;}
    public required decimal HourlyRate {get; set;}
    public ICollection<Shift> Shifts {get; set;} = new List<Shift>();

    public required User User {get; set;}
}

