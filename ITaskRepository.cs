using TaskSystem.Core;
public interface ITaskRepository
{
    
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();        
    Task<TaskItem> GetByIdAsync(int id);
    Task AddAsync(TaskItem task); 
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id); 
}