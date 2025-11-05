using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TaskManagement.Repository;
using Model = TaskManagement.Model;

namespace TaskManagement.Tests.Repository
{
    public class WhenCallingGetTaskAsync : BaseTest
    {
        

        [Test]
        public async Task WthExistingId_ShouldReturnTask()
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

                var result = await repository.GetTaskAsync(taskId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Id, Is.EqualTo(taskId));
            }
        }

        [Test]
        public async Task WithNonExistingid_ShouldReturnNull()
        {
            await using (var context = new TaskDbContext(Options))
            {
                var repository = new TaskRepository(context);

                var result = await repository.GetTaskAsync(Guid.NewGuid());
                Assert.That(result, Is.Null);
            }
        }
    }
}
