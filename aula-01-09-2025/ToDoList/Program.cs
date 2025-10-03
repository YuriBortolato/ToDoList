using Microsoft.EntityFrameworkCore;
using ToDoList.Context;
using ToDoList.Entities;

namespace ToDoList
{
    public class Program
    {
        private const string _connection = "Server=localhost;" +
            "Port=3307;" +
            "Database=umfg_todo_list;" +
            "Uid=root;" +
            "Pwd=root;";

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //faz a conexao entre o software e banco de dados
            builder.Services.AddDbContext<MySqlContext>(options 
                => options.UseMySQL(_connection));

            var app = builder.Build();

            List<Todo> todos = new List<Todo>();

            // implementar CRUD

            //POST - Criar uma nova tarefa - equivalente ao Create
            app.MapPost("/todos", (Todo todo, MySqlContext context) =>
            {
                if (todo == null || string.IsNullOrWhiteSpace(todo.Title))
                    return Results.BadRequest("Register null!");

                context.Todos.Add(todo);
                context.SaveChanges();

                return Results.Ok(todo);
            });

            //GET - Consulta todas ou uma tarefa - equivalente ao Retrieve
            app.MapGet("/todos", (MySqlContext context) =>
            {
                return Results.Ok(context.Todos.Where(x => x.IsActive).ToList());
            });

            app.MapGet("/todos/{id}", (string id, MySqlContext context) =>
            {
                Guid idConvertido = Guid.Parse(id);

                /*
                    o comando abaixo executa o seguinte script SQL na base de dados
                    SELECT * FROM todos WHERE Id = idConvertido AND IsActive = true
                 */

                Todo? todo = context.Todos
                    .Where(x => x.Id == idConvertido && x.IsActive)
                    .FirstOrDefault();

                if (todo != null)
                    return Results.Ok(todo);

                return Results.NotFound("Todo not found for id " + id + "!");
            });

            //PUT - Altera uma tarefa - equivalente ao Update do SQL
            app.MapPut("/todos/{id}", (string id, Todo input, MySqlContext context) =>
            {
                Guid idConvertido = new Guid(id);
                Todo? todo = context.Todos
                    .Where(x => x.Id == idConvertido && x.IsActive)
                    .FirstOrDefault();

                if (todo == null)
                    return Results.NotFound("Todo not found for id " + id + "!");

                todo.Title = input.Title;
                todo.IsActive = input.IsActive;

                context.Todos.Update(todo);
                context.SaveChanges();

                return Results.Ok(todo);
            });

            //DELETE - Realiza a exclusao lógica (campo IsActive) do registro
            //- equivalente ao Delete do SQL
            app.MapDelete("/todos/{id}", (string id, MySqlContext context) =>
            {
                Guid idConvertido = new Guid(id);
                Todo? todo = context.Todos
                    .Where(x => x.Id == idConvertido && x.IsActive)
                    .FirstOrDefault();

                if (todo == null)
                    return Results.NotFound("Todo not found for id " + id + "!");

                todo.IsActive = false;

                context.Todos.Update(todo);
                context.SaveChanges();

                return Results.NoContent();
            });

            //GET - Consulta todas ou uma tarefa - equivalente ao Retrieve
            app.MapGet("/todos/search", (string? query, MySqlContext context) =>
            {
                if (string.IsNullOrWhiteSpace(query))
                    return Results.BadRequest("Parâmetro 'query' é obrigatório.");

                var todos = context.Todos
                    .Where(x => x.IsActive && x.Title.Contains(query))
                    .ToList();

                return Results.Ok(todos);
            });

            // PATCH - Marcar tarefa como concluída
            app.MapPatch("/todos/{id}/complete", (string id, MySqlContext context) =>
            {
                if (!Guid.TryParse(id, out var idConvertido))
                    return Results.BadRequest("Id inválido!");

                var todo = context.Todos
                    .Where(x => x.Id == idConvertido && x.IsActive)
                    .FirstOrDefault();

                if (todo == null)
                    return Results.NotFound($"Todo não encontrado para o id {id}");

                if (todo.IsCompleted)
                    return Results.BadRequest("Essa tarefa já foi concluída.");

                todo.IsCompleted = true;

                context.Todos.Update(todo);
                context.SaveChanges();

                return Results.Ok(todo);
            });


            app.Run();
        }
    }
}
