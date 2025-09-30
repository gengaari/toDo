using System.Collections.Generic;
using WebApplication5.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TodoTask> Tasks { get; set; }
    }
}
