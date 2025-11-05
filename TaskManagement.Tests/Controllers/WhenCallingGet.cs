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

public class WhenCallingGet : BaseTest
{
    [Test]
    public async Task WithExistingId_ReturnsOkResult()
    {
        var taskId = Guid.NewGuid();
        MockRepo.Setup(repo => repo.GetTaskAsync(taskId))
            .ReturnsAsync(new Model.Task { Id = taskId });
        
        var result = await Controller.GetTaskAsync(taskId);
        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    public async Task WithNonExistingId_ReturnsNotFound()
    {
        MockRepo.Setup(repo => repo.GetTaskAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Model.Task)null);
        
        var result = await Controller.GetTaskAsync(Guid.NewGuid());

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }
}