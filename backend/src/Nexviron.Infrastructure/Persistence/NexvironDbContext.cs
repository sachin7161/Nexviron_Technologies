using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nexviron.Domain.Entities;
using Nexviron.Infrastructure.Identity;

namespace Nexviron.Infrastructure.Persistence;

public class NexvironDbContext
    : IdentityDbContext<AppUser, AppRole, string>
{
    public NexvironDbContext(
        DbContextOptions<NexvironDbContext> options)
        : base(options)
    {
    }

    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<Technology> Technologies { get; set; } = null!;
    public DbSet<Enquiry> Enquiries { get; set; } = null!;
    public DbSet<Testimonial> Testimonials { get; set; } = null!;
    public DbSet<TeamMember> TeamMembers { get; set; } = null!;
    public DbSet<JobPosition> JobPositions { get; set; } = null!;

    public DbSet<JobApplication> JobApplications { get; set; } = null!;
    public DbSet<BusinessProfile> BusinessProfile { get; set; } = null!;

    public DbSet<SiteSetting> SiteSettings { get; set; } = null!;
}