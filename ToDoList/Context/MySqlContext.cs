using Microsoft.EntityFrameworkCore;
using ToDoList.Entities;

namespace ToDoList.Context
{
    public sealed class MySqlContext : DbContext
    {
        public DbSet<Todo> Todos { get; set; }
    }
}
