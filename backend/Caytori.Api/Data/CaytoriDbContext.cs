using System.Text.RegularExpressions;
using Caytori.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Caytori.Api.Data;

public class CaytoriDbContext(DbContextOptions<CaytoriDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketActivity> TicketActivity => Set<TicketActivity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Company>().ToTable("companies");
        b.Entity<AppUser>().ToTable("users");
        b.Entity<Ticket>().ToTable("tickets");
        b.Entity<TicketComment>().ToTable("ticket_comments");
        b.Entity<TicketActivity>().ToTable("ticket_activity");

        b.Entity<Ticket>().HasMany(t => t.Comments).WithOne().HasForeignKey(c => c.TicketId);
        b.Entity<Ticket>().HasMany(t => t.Activity).WithOne().HasForeignKey(a => a.TicketId);

        // Map PascalCase properties to the snake_case columns in database/001_tickets_schema.sql
        foreach (var entity in b.Model.GetEntityTypes())
            foreach (var p in entity.GetProperties())
                p.SetColumnName(Regex.Replace(p.Name, "(?<!^)([A-Z])", "_$1").ToLowerInvariant());
    }
}
