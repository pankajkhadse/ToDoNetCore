using Microsoft.EntityFrameworkCore;
using ToDoApp.Data.models;

namespace ToDoApp.Data
{
    public class ToDoDbContext:DbContext
    {
        public ToDoDbContext(DbContextOptions<ToDoDbContext> options) : base(options) { }

       public DbSet<ToDo> ToDoTable { get; set; }
    }   

}
