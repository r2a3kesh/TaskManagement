using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Tests.Repository
{
    public class WhenCallingUpdateStatusAsync : BaseTest
    {
        [Test]
        public async Task WitExistingTask_ShouldUpdateTaskColumn()
        {
            var taskId = Guid.NewGuid();
            var originalColumnId = Guid.NewGuid();
            var newColumnId = Guid.NewGuid();

            await using (var context = new TaskDbContext(Options))
            {
                context.BoardColumn.Add(new Model.BoardColumn { Id = originalColumnId, Name = "Original Column" });
                context.BoardColumn.Add(new Model.BoardColumn { Id = newColumnId, Name = "New Column" });
                context.Tasks.Add(new Model.Task { Id = taskId, Name = "Test Task", ColumnId = originalColumnId });
                await context.SaveChangesAsync();
            }

            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                await repository.UpdateStatusAsync(taskId, newColumnId);
            }
            await using (var context = new TaskDbContext(Options))
            {
                var task = await context.Tasks.FindAsync(taskId);
                Assert.That(task, Is.Not.Null);
                Assert.That(task.ColumnId, Is.EqualTo(newColumnId));
            }
        }

        [Test]
        public void UpdateStatusAsync_WithNonExistingTask_ShouldThrowException()
        {
            var taskId = Guid.NewGuid();
            var newColumnId = Guid.NewGuid();

            using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);
                Assert.ThrowsAsync<ArgumentException>(async () => await repository.UpdateStatusAsync(taskId, newColumnId));
            }
        }
    }
}
