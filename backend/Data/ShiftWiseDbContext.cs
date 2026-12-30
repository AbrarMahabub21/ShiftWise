
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Models;

namespace ShiftWise.Api.Data;

public class ShiftWiseDbContext: IdentityDbContext<User>
{

    public ShiftWiseDbContext(DbContextOptions<ShiftWiseDbContext> options) : base(options )
    {
        
    }
    public DbSet<Employer> Employers{get; set;}
    public DbSet<Shift> Shifts {get; set;}


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

    /////// CONFIGURATION FOR USER ENTITY ////////////
        builder.Entity<User>()
        .Property(x => x.FullName)
        .HasMaxLength(50)
        .IsRequired();


    /////// CONFIGURATION FOR EMPLOYER ENTITY ////////////
        builder.Entity<Employer>()
        .Property(x => x.Name)
        .HasMaxLength(100)
        .IsRequired();

        builder.Entity<Employer>()
        .Property(x => x.HourlyRate)
        .HasPrecision(10,2);

    
    /////// CONFIGURATION FOR SHIFT ENTITY ////////////
        builder.Entity<Shift>()
        .Property(x => x.HourlyRateSnapshot)
        .HasPrecision(10,2);

        // EF core automatically handles Date, Start, EndTime, BreakMinutes // 

    /////// Relationship Configuration ///////////
     builder.Entity<Shift>()
     .HasOne(x => x.Employer)
     .WithMany(x => x.Shifts)
     .HasForeignKey(x => new{x.EmployerId, x.UserId})
     .HasPrincipalKey(x => new{x.Id, x.UserId})
     .OnDelete(DeleteBehavior.Restrict);
    }
}