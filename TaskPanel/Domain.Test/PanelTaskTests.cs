/*
namespace Domain.Test;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]

public class PanelTaskTests
{
    
    [TestMethod]
    public void ConstructorWithValidData()
    {
        DateTime validExpirationDate = DateTime.Now.AddDays(5);
        Panel panel = new Panel();
        string taskStatus = "active";

        PanelTask panelTask = new PanelTask("Valid Task", "high", "Valid description", validExpirationDate, panel, taskStatus);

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
        PanelTask panelTask = new PanelTask();
        
        Assert.IsNotNull(panelTask);
    }
    [TestMethod]
    public void CreateTaskWithTitle()
    {
        PanelTask panelTask = new PanelTask();
        var titleExpected = "Task Title";
        panelTask.TaskTitle = titleExpected;
        Assert.AreEqual(titleExpected, panelTask.TaskTitle);
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleEmptyException()
    {
        string taskTitleExpected = "";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskTitle = taskTitleExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleNullException()
    {
        string? taskTitleExpected = null;
        PanelTask panelTask = new PanelTask();
        panelTask.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskTitle = taskTitleExpected));
    }
    [TestMethod]
    
    public void CreateTaskWithPriorityHigh()
    {
        PanelTask panelTask = new PanelTask();
        var priorityExpected = "high";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }
    [TestMethod]
    public void CreateTaskWithPriorityMedium()
    {
        PanelTask panelTask = new PanelTask();
        var priorityExpected = "medium";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }
    [TestMethod]
    
    public void CreateTaskWithPriorityLow()
    {
        PanelTask panelTask = new PanelTask();
        var priorityExpected = "low";
        panelTask.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, panelTask.TaskPriority);
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityEmptyException()
    {
        string taskPriorityExpected = "";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskPriority = taskPriorityExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityNullException()
    {
        string? taskPriorityExpected = null;
        PanelTask panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskPriority = taskPriorityExpected));
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityAnotherWordException()
    {
        string taskPriorityExpected = "urgent";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskPriority = taskPriorityExpected));
    }
    
    [TestMethod]
    public void CreateTaskWithDescription()
    {
        PanelTask panelTask = new PanelTask();
        var descriptionExpected = "Description is key for a good task";
        panelTask.TaskDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, panelTask.TaskDescription);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionEmptyException()
    {
        string taskDescriptionExpected = "";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskDescription = taskDescriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionNullException()
    {
        string? taskDescriptionExpected = null;
        PanelTask panelTask = new PanelTask();
        panelTask.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskDescription = taskDescriptionExpected));
    }
    
    [TestMethod]
    public void CreateTaskWithExpirationDate()
    {
        PanelTask panelTask = new PanelTask();
        DateTime expirationDate = new DateTime(2026, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateExpired()
    {
        PanelTask panelTask = new PanelTask();
        DateTime expirationDate = new DateTime(2020, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateTooFar()
    {
        PanelTask panelTask = new PanelTask();
        DateTime expirationDate = new DateTime(2201, 1, 1);
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateToday()
    {
        PanelTask panelTask = new PanelTask();
        DateTime expirationDate = DateTime.Now;
        panelTask.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, panelTask.TaskExpirationDate);
    }
    
   
    [TestMethod]
    
    public void CreateTaskWithStatusActive()
    {
        PanelTask panelTask = new PanelTask();
        var statusExpected = "active";
        panelTask.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, panelTask.TaskStatus);
    }
    [TestMethod]
    public void CreateTaskWithStatusExpired()
    {
        PanelTask panelTask = new PanelTask();
        var statusExpected = "expired";
        panelTask.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, panelTask.TaskStatus);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusEmptyException()
    {
        string taskStatusExpected = "";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskStatus = taskStatusExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusNullException()
    {
        string? taskStatusExpected = null;
        PanelTask panelTask = new PanelTask();
        panelTask.TaskPriority = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskStatus = taskStatusExpected));
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusAnotherWordException()
    {
        string taskStatusExpected = "check";
        PanelTask panelTask = new PanelTask();
        panelTask.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => panelTask.TaskStatus = taskStatusExpected));
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorWithInvalidTitleThrowsException()
    {
        DateTime validExpirationDate = DateTime.Now.AddDays(5);
        Panel panel = new Panel();
        string taskStatus = "active";

        PanelTask panelTask = new PanelTask("", "high", "Valid description", validExpirationDate, panel, taskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorExpiredDateThrowsException()
    {
        DateTime expiredDate = DateTime.Now.AddDays(-1);
        Panel panel = new Panel();
        string taskStatus = "active";

        PanelTask panelTask = new PanelTask("Valid Task", "high", "Valid description", expiredDate, panel, taskStatus);
    }

    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void ConstructorInvalidStatusThrowsException()
    {
        DateTime validExpirationDate = DateTime.Now.AddDays(5);
        Panel panel = new Panel();
        string taskStatus = "invalidStatus";

        PanelTask panelTask = new PanelTask("Valid Task", "high", "Valid description", validExpirationDate, panel, taskStatus);
    }
    
    [TestMethod]
    public void IsExpiredWhenTaskExpirationIsInTheFuture()
    {
        PanelTask panelTask = new PanelTask();
        panelTask.TaskExpirationDate = DateTime.Now.AddDays(1); 
        Assert.IsFalse(panelTask.IsExpired());
    }
    

    [TestMethod]
    public void UpdateStatusPanelTaskWhenTaskIsNotExpiredStatusRemainsActive()
    {
        PanelTask panelTask = new PanelTask();
        panelTask.TaskExpirationDate = DateTime.Now.AddDays(1); 
        panelTask.TaskStatus = "active"; 
        panelTask.UpdateStatusPanelTask();

        Assert.AreEqual("active", panelTask.TaskStatus); 
    }
}
*/
