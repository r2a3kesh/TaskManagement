
using Moq;
using NUnit.Framework;
using TaskManagement.Model.Dto;
using TaskManagement.Api;
using TaskManagement.Repository;
namespace TaskManagement.Tests.Controllers;
public class BaseTest
{
    protected Mock<ITaskRepository> MockRepo;
    protected TaskController Controller;

    [SetUp]
    public void Setup()
    {
        MockRepo = new Mock<ITaskRepository>();
        Controller = new TaskController(MockRepo.Object);
    }
}