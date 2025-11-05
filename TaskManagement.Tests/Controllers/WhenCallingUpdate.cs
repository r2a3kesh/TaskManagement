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

public class WhenCallingUpdate : BaseTest
{
    [Test]
    public async Task WithExistingId_ReturnsOkResult()
    {
        var taskId = Guid.NewGuid();
        var updateTaskDto = new UpdateTaskDto("Updated Task", null, null, false);
        MockRepo.Setup(repo => repo.GetTaskAsync(taskId))
            .ReturnsAsync(new Model.Task { Id = taskId });
        MockRepo.Setup(repo => repo.UpdateTaskAsync(It.IsAny<Model.Task>()))
            .ReturnsAsync(new Model.Task());

        var result = await Controller.Update(taskId, updateTaskDto);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    public async Task WithNonExistingId_ReturnsNotFound()
    {
        var updateTaskDto = new UpdateTaskDto("Updated Task", null, null, false);
        MockRepo.Setup(repo => repo.GetTaskAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Model.Task)null);

        var result = await Controller.Update(Guid.NewGuid(), updateTaskDto);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }
}