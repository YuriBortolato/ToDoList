namespace ToDoList.Entities
{
    public class Todo
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatAt { get; set; } = DateTime.Now;


        public bool IsCompleted { get; set; } = false;
        //public Todo(string title)
        //{
        //    Title = title ?? throw new ArgumentNullException("title"); ;            
        //}
    }
}
