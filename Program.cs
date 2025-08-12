using TaskManagementAPI.Data;
using TaskManagementAPI.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
{
    
}

namespace TaskManagementAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
       
            IServiceCollection serviceCollection = builder.Services.AddDbContext<TaskDbContext>(opt => opt.UseInMemoryDatabase("TaskDb"));

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
                var work = new Category { Name = "Work" };
                var home = new Category { Name = "Home" };
                db.Categories.AddRange(work, home);
                db.Tasks.AddRange(
                    new TaskItem { Title = "Finish report", IsCompleted = false, DueDate = DateTime.UtcNow.AddDays(3), Category = work },
                    new TaskItem { Title = "Clean kitchen", IsCompleted = false, DueDate = DateTime.UtcNow.AddDays(1), Category = home }
                );
                db.SaveChanges();
            }

            app.Run();
        }
    }
 }
