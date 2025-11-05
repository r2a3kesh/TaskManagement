using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Tests.Repository
{
    public class WhenCallingDeleteTaskAsync : BaseTest
    {
        [Test]
        public async Task DeleteTaskAsync_WithExistingId_ShouldReturnTrue()
        {
            var taskId = Guid.NewGuid();
            await using (var context = new TaskDbContext(Options))
            {
                context.Tasks.Add(new Model.Task { Id = taskId, Name = "Test Task" });
                await context.SaveChangesAsync();
            }

            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                var result = await repository.DeleteTaskAsync(taskId);

                Assert.That(result, Is.True);
            }
        }

        [Test]
        public async Task WithNonExistingId_ShuldReturnFalse()
        {
            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                var result = await repository.DeleteTaskAsync(Guid.NewGuid());

                Assert.That(result, Is.False);
            }
        }

        [Test]
        public async Task DeleteTaskAsync_WithExistingId_ShouldDeleteTaskFromDatabase()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            await using (var context = new TaskDbContext(Options))
            {
                context.Tasks.Add(new Model.Task { Id = taskId, Name = "Test Task" });
                await context.SaveChangesAsync();
            }

            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                // Act
                var result = await repository.DeleteTaskAsync(taskId);

                // Assert
                Assert.That(result, Is.True);
            }

            await using (var context = new TaskDbContext(Options))
            {
                var task = await context.Tasks.FindAsync(taskId);
                Assert.That(task, Is.Null);
            }
        }
    }
}
