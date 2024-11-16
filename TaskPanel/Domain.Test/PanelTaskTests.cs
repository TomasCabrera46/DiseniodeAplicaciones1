/*
namespace Domain.Test;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

namespace Domain.Test;

[TestClass]
public class PanelTaskTests
{
    [TestMethod]
    public void ConstructorWithValidData()
    {
        var validExpirationDate = DateTime.Now.AddDays(5);
        var panel = new Panel();
        var taskStatus = "active";

        var panelTask = new PanelTask("Valid Task", "high", "Valid description", validExpirationDate, panel,
            taskStatus);

        Assert.AreEqual("Valid Task", panelTask.TaskTitle);
        Assert.AreEqual("high", panelTask.TaskPriority);
        Assert.AreEqual("Valid description", panelTask.TaskDescription);
        Assert.AreEqual(validExpirationDate, panelTask.TaskExpirationDate);
        Assert.AreEqual(panel, panelTask.Panel);
        Assert.AreEqual("active", panelTask.TaskStatus);
    }

    [TestMethod]
    public void CreateTask()
    {
        var panelTask = new PanelTask();

        Assert.IsNotNull(panelTask);
    }

    [TestMethod]
    public void CreateTaskWithTitle()
    {
        var panelTask = new PanelTask();
        var titleExpected = "Task Title";
        panelTask.TaskTitle = titleExpected;
        Assert.AreEqual(titleExpected, panelTask.TaskTitle);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleEmptyException()
    {
        var taskTitleExpected = "";
        var panelTask = new PanelTask();
        panelTask.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskTitle = taskTitleExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleNullException()
    {
        string? taskTitleExpected = null;
        var panelTask = new PanelTask();
        panelTask.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskTitle = taskTitleExpected);
    }

    [TestMethod]
    public void CreateTaskWithPriorityHigh()
    {
        var panelTask = new PanelTask();
        var priorityExpected = "high";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }

    [TestMethod]
    public void CreateTaskWithPriorityMedium()
    {
        var panelTask = new PanelTask();
        var priorityExpected = "medium";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }

    [TestMethod]
    public void CreateTaskWithPriorityLow()
    {
        var panelTask = new PanelTask();
        var priorityExpected = "low";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityEmptyException()
    {
        var taskPriorityExpected = "";
        var panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskPriority = taskPriorityExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityNullException()
    {
        string? taskPriorityExpected = null;
        var panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskPriority = taskPriorityExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityAnotherWordException()
    {
        var taskPriorityExpected = "urgent";
        var panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskPriority = taskPriorityExpected);
    }

    [TestMethod]
    public void CreateTaskWithDescription()
    {
        var panelTask = new PanelTask();
        var descriptionExpected = "Description is key for a good task";
        panelTask.TaskDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, panelTask.TaskDescription);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionEmptyException()
    {
        var taskDescriptionExpected = "";
        var panelTask = new PanelTask();
        panelTask.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskDescription = taskDescriptionExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionNullException()
    {
        string? taskDescriptionExpected = null;
        var panelTask = new PanelTask();
        panelTask.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskDescription = taskDescriptionExpected);
    }

    [TestMethod]
    public void CreateTaskWithExpirationDate()
    {
        var panelTask = new PanelTask();
        var expirationDate = new DateTime(2026, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateExpired()
    {
        var panelTask = new PanelTask();
        var expirationDate = new DateTime(2020, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateTooFar()
    {
        var panelTask = new PanelTask();
        var expirationDate = new DateTime(2201, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateToday()
    {
        var panelTask = new PanelTask();
        var expirationDate = DateTime.Now;
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }


    [TestMethod]
    public void CreateTaskWithStatusActive()
    {
        var panelTask = new PanelTask();
        var statusExpected = "active";
        panelTask.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, panelTask.TaskStatus);
    }

    [TestMethod]
    public void CreateTaskWithStatusExpired()
    {
        var panelTask = new PanelTask();
        var statusExpected = "expired";
        panelTask.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, panelTask.TaskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusEmptyException()
    {
        var taskStatusExpected = "";
        var panelTask = new PanelTask();
        panelTask.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskStatus = taskStatusExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusNullException()
    {
        string? taskStatusExpected = null;
        var panelTask = new PanelTask();
        panelTask.TaskPriority = taskStatusExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskStatus = taskStatusExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusAnotherWordException()
    {
        var taskStatusExpected = "check";
        var panelTask = new PanelTask();
        panelTask.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>(() => panelTask.TaskStatus = taskStatusExpected);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorWithInvalidTitleThrowsException()
    {
        var validExpirationDate = DateTime.Now.AddDays(5);
        var panel = new Panel();
        var taskStatus = "active";

        var panelTask = new PanelTask("", "high", "Valid description", validExpirationDate, panel, taskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorExpiredDateThrowsException()
    {
        var expiredDate = DateTime.Now.AddDays(-1);
        var panel = new Panel();
        var taskStatus = "active";

        var panelTask = new PanelTask("Valid Task", "high", "Valid description", expiredDate, panel, taskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorInvalidStatusThrowsException()
    {
        var validExpirationDate = DateTime.Now.AddDays(5);
        var panel = new Panel();
        var taskStatus = "invalidStatus";

        var panelTask = new PanelTask("Valid Task", "high", "Valid description", validExpirationDate, panel,
            taskStatus);
    }

    [TestMethod]
    public void IsExpiredWhenTaskExpirationIsInTheFuture()
    {
        var panelTask = new PanelTask();
        panelTask.TaskExpirationDate = DateTime.Now.AddDays(1);
        Assert.IsFalse(panelTask.IsExpired());
    }


    [TestMethod]
    public void UpdateStatusPanelTaskWhenTaskIsNotExpiredStatusRemainsActive()
    {
        var panelTask = new PanelTask();
        panelTask.TaskExpirationDate = DateTime.Now.AddDays(1);
        panelTask.TaskStatus = "active";
        panelTask.UpdateStatusPanelTask();

        Assert.AreEqual("active", panelTask.TaskStatus);
    }
}
*/
