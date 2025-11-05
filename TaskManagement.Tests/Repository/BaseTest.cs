using Microsoft.EntityFrameworkCore;
using TaskManagement.Repository;
namespace TaskManagement.Tests.Repository
{
    public class BaseTest
    {
        protected DbContextOptions<TaskDbContext> Options;

        [SetUp]
        public void Setup()
        {
            Options = new DbContextOptionsBuilder<TaskDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

    }
}
