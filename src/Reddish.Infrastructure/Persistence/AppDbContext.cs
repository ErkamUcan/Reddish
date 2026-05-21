using Microsoft.EntityFrameworkCore;
using Reddish.Domain.Entities;

namespace Reddish.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<StudySession> StudySessions => Set<StudySession>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<TaskItem> TaskItems { get; set; }
    public DbSet<Notification> Notifications { get; set; }
}

