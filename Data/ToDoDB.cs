using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SQLite;

namespace CetTodoApp.Data
{
    public class ToDoDB
    {
        private SQLiteAsyncConnection? _database;

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "todos.db3");
            _database = new SQLiteAsyncConnection(databasePath);

            await _database.CreateTableAsync<TodoItem>();
        }

        public async Task CreateAsync(TodoItem item)
        {
            await InitAsync();
            await _database!.InsertAsync(item);
        }

        public async Task CreateAsync(string title, DateTime dueDate)
        {
            var item = new TodoItem
            {
                Title = title,
                DueDate = dueDate
            };

            await CreateAsync(item);
        }

        public async Task TogleCompletionStatusAync(TodoItem item)
        {
            await InitAsync();
            item.IsComplete = !item.IsComplete;
            await _database!.UpdateAsync(item);
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            await InitAsync();
            return await _database!
                .Table<TodoItem>()
                .OrderByDescending(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<List<TodoItem>> GetRecentlyCompletedOrNotCompletedAsync()
        {
            await InitAsync();
            var threshold = DateTime.Now.AddDays(-1);

            return await _database!
                .Table<TodoItem>()
                .Where(t =>
                    !t.IsComplete ||          
                    (t.IsComplete && t.DueDate > threshold)  
                )
                .OrderByDescending(t => t.DueDate)
                .ToListAsync();
        }
        public async Task DeleteAsync(TodoItem item)
        {
            await InitAsync();
            await _database!.DeleteAsync(item);
        }
    }
}
