using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TaskManagementAPI.models;

namespace TaskManagementAPI.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
