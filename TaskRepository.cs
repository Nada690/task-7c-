using Microsoft.EntityFrameworkCore;
using TaskSystem.Core; // استبدليها باسم مشروع الـ Core عندك

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        [cite_start] return await _context.Tasks.ToListAsync(); [cite: 43]
    }

    public async Task<TaskItem> GetByIdAsync(int id)
    {
        [cite_start] return await _context.Tasks.FindAsync(id); [cite: 43]
    }

    public async Task AddAsync(TaskItem task)
    {
        [cite_start] await _context.Tasks.AddAsync(task); [cite: 42]
        [cite_start] await _context.SaveChangesAsync(); [cite: 49]
    }

    public async Task UpdateAsync(TaskItem task)
    {
        [cite_start] _context.Tasks.Update(task); [cite: 44]
        [cite_start] await _context.SaveChangesAsync(); [cite: 49]
    }

    public async Task DeleteAsync(int id)
    {
        var task = await GetByIdAsync(id);
        if (task != null)
        {
            [cite_start] _context.Tasks.Remove(task); [cite: 45]
            [cite_start] await _context.SaveChangesAsync(); [cite: 49]
        }
    }
}