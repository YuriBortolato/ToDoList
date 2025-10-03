using Microsoft.EntityFrameworkCore;
using ToDoList.Entities;

namespace ToDoList.Context
{
    public sealed class MySqlContext : DbContext
    {
        public DbSet<Todo> Todos { get; set; }

        public MySqlContext(DbContextOptions<MySqlContext> options) : base(options)
        {
            if (Database.GetPendingMigrations().Any())
                Database.Migrate();
        }

        /// <summary>
        /// Utilizando do polimorfismo vamos configurar as tabelas do nosso banco de dados
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //mapear a classe Todo para uma tabela no banco de dados

            modelBuilder.Entity<Todo>().HasKey(x => x.Id);
            modelBuilder.Entity<Todo>().Property(x => x.Title).IsRequired();
            modelBuilder.Entity<Todo>().Property(x => x.IsActive).IsRequired();
            modelBuilder.Entity<Todo>().Property(x => x.CreatAt).IsRequired();
            modelBuilder.Entity<Todo>().Property(x => x.IsCompleted).IsRequired();
        }
    }    
}
