namespace ToDoList.Entities
{
    public class Todo
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}
