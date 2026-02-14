using Microsoft.EntityFrameworkCore;
using TaskModel = TodoApi.Models.Task;

namespace TodoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskModel> Tasks => Set<TaskModel>();
}