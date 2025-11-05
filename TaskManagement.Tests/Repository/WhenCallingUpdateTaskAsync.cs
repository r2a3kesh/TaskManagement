using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Tests.Repository
{
    public class WhenCallingUpdateTaskAsync : BaseTest
    {
        
         [Test]
        public async Task WithExistingId_ShouldUpdateTaskInDatabase()
        {
            var taskId = Guid.NewGuid();
            await using (var context = new TaskDbContext(Options))
            {
                context.Tasks.Add(new Model.Task { Id = taskId, Name = "Test Task" });
                await context.SaveChangesAsync();
            }

            var newName = "New Name";
            var newDescription = "New Description";
            var newDeadline = DateTime.UtcNow;

            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);
                var taskToUpdate = await context.Tasks.FindAsync(taskId);
                taskToUpdate.Name = newName;
                taskToUpdate.Description = newDescription;
                taskToUpdate.DueDate = newDeadline;

                var result = await repository.UpdateTaskAsync(taskToUpdate);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Name, Is.EqualTo(newName));
                Assert.That(result.Description, Is.EqualTo(newDescription));
            }

            await using (var context = new TaskDbContext(Options))
            {
                var task = await context.Tasks.FindAsync(taskId);
                Assert.That(task, Is.Not.Null);
                Assert.That(task.Name, Is.EqualTo(newName));
                Assert.That(task.Description, Is.EqualTo(newDescription));
            }
        }

        [Test]
        public void WithNonExistingId_ShouldThrowException()
        {
            using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                Assert.ThrowsAsync<ArgumentException>(async () => await repository.UpdateTaskAsync(new Model.Task { Id = Guid.NewGuid() }));
            }
        }
    }
}
