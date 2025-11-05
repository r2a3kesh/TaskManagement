using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api;
using TaskManagement.Repository;
using Model = TaskManagement.Model;
using TaskManagement.Model.Dto;
namespace TaskManagement.Tests.Controllers;

public class WhenCallingCreate : BaseTest
{
    [Test]
    public async Task WithValidModel_ReturnsOkResult()
    {
        var createTaskDto = new CreateTaskDto(Guid.NewGuid(), "Test Task", null, null);
        MockRepo.Setup(repo => repo.CreateTaskAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>()))
            .ReturnsAsync(new Model.Task());

        var result = await Controller.Create(createTaskDto);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }
    
    [Test]
    public async Task WithNullRequest_ShouldReturnBadRequest()
    {
        var taskRepositoryMock = new Mock<ITaskRepository>();
        var controller = new TaskController(taskRepositoryMock.Object);

        var result = await controller.Create(null);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task WithNullOrEmptyName_ShouldReturnBadRequest()
    {
       
        var taskRepositoryMock = new Mock<ITaskRepository>();
        var controller = new TaskController(taskRepositoryMock.Object);
        var request = new CreateTaskDto(Guid.Empty, String.Empty, null, null);

        var result = await controller.Create(request);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }
}