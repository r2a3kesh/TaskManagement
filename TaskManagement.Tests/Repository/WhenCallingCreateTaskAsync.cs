using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Tests.Repository
{
    public class WhenCallingCreateTaskAsync : BaseTest
    {

        [Test]
        public async Task ShouldAddTaskToDatabase()
        {
            var columnId = Guid.NewGuid();
            var name = "Test Task";
            var description = "Test Description";
            var deadline = DateTime.UtcNow.AddDays(1);

            await using (var context = new TaskDbContext(Options))
            {
                context.BoardColumn.Add(new Model.BoardColumn { Id = columnId, Name = "Test Column" });
                await context.SaveChangesAsync();
            }

            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                var result = await repository.CreateTaskAsync(columnId, name, description, deadline);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Name, Is.EqualTo(name));
            }

            await using (var context = new TaskDbContext(Options))
            {
                var task = await context.Tasks.FirstOrDefaultAsync(t => t.Name == name);
                Assert.That(task, Is.Not.Null);
            }
        }
        [Test]
        public void WithNonExistingColumn_ShouldThrowException()
        {
            var columnId = Guid.NewGuid();
            var name = "Test Task";
            var description = "Test Description";
            var deadline = DateTime.UtcNow.AddDays(1);

            using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                Assert.ThrowsAsync<ArgumentException>(async () => await repository.CreateTaskAsync(columnId, name, description, deadline));
            }
        }
    }
}
