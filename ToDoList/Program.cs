using ToDoList.Entities;

namespace ToDoList
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAuthorization();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.UseAuthorization();

            List<Todo> todos = new List<Todo>();

            // implementar CRUD

            //POST - Criar uma nova tarefa - equivalente ao Create
            app.MapPost("/todos", (Todo todo) =>
            {
                if (todo == null)
                    return Results.BadRequest("Register null!");

                todos.Add(todo);

                return Results.Ok(todo);
            });

            //GET - Consulta todas ou uma tarefa - equivalente ao Retrieve
            app.MapGet("/todos", () => 
            {
                return Results.Ok(todos);
            });

            app.MapGet("/todos/{id}", (string id) => 
            {
                Guid idConvertido = Guid.Parse(id);

                foreach (Todo item in todos)
                {
                    if (item.Id == idConvertido)
                        return Results.Ok(item);
                }

                return Results.NotFound("Todo not found!");
            });

            app.Run();
        }
    }
}
