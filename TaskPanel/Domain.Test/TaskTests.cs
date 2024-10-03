namespace Domain.Test;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]

public class TaskTests
{
    [TestMethod]

    public void CreateTask()
    {
        Task task = new Task();
        
        Assert.IsNotNull(task);
    }
    [TestMethod]
    public void CreateTaskWithTitle()
    {
        Task task = new Task();
        var titleExpected = "Task Title";
        task.TaskTitle = titleExpected;
        Assert.AreEqual(titleExpected, task.TaskTitle);
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleEmptyException()
    {
        string taskTitleExpected = "";
        Task task = new Task();
        task.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskTitle = taskTitleExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskTitleNullException()
    {
        string? taskTitleExpected = null;
        Task task = new Task();
        task.TaskTitle = taskTitleExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskTitle = taskTitleExpected));
    }
    [TestMethod]
    
    public void CreateTaskWithPriorityHigh()
    {
        Task task = new Task();
        var priorityExpected = "high";
        task.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, task.TaskPriority);
    }
    [TestMethod]
    public void CreateTaskWithPriorityMedium()
    {
        Task task = new Task();
        var priorityExpected = "medium";
        task.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, task.TaskPriority);
    }
    [TestMethod]
    
    public void CreateTaskWithPriorityLow()
    {
        Task task = new Task();
        var priorityExpected = "low";
        task.TaskPriority = priorityExpected;
        Assert.AreEqual(priorityExpected, task.TaskPriority);
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityEmptyException()
    {
        string taskPriorityExpected = "";
        Task task = new Task();
        task.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskPriority = taskPriorityExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityNullException()
    {
        string? taskPriorityExpected = null;
        Task task = new Task();
        task.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskPriority = taskPriorityExpected));
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPriorityAnotherWordException()
    {
        string taskPriorityExpected = "urgent";
        Task task = new Task();
        task.TaskPriority = taskPriorityExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskPriority = taskPriorityExpected));
    }
    
    [TestMethod]
    public void CreateTaskWithDescription()
    {
        Task task = new Task();
        var descriptionExpected = "Description is key for a good task";
        task.TaskDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, task.TaskDescription);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionEmptyException()
    {
        string taskDescriptionExpected = "";
        Task task = new Task();
        task.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskDescription = taskDescriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskDescriptionNullException()
    {
        string? taskDescriptionExpected = null;
        Task task = new Task();
        task.TaskDescription = taskDescriptionExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskDescription = taskDescriptionExpected));
    }
    
    [TestMethod]
    public void CreateTaskWithExpirationDate()
    {
        Task task = new Task();
        DateTime expirationDate = new DateTime(2026, 1, 1);
        task.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, task.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateExpired()
    {
        Task task = new Task();
        DateTime expirationDate = new DateTime(2020, 1, 1);
        task.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, task.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateTooFar()
    {
        Task task = new Task();
        DateTime expirationDate = new DateTime(2201, 1, 1);
        task.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, task.TaskExpirationDate);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void CreateTaskWithExpirationDateToday()
    {
        Task task = new Task();
        DateTime expirationDate = DateTime.Now;
        task.TaskExpirationDate = expirationDate;
        Assert.AreEqual(expirationDate, task.TaskExpirationDate);
    }
    
    /*[TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskPanelNullException()
    {
        Task task = new Task ();
        Panel taskPanelNull = null;
        task.TaskPanel = taskPanelNull;
        Assert.ThrowsException<TaskException>(() => task.TaskPanel = null);
    }*/
    
    [TestMethod]
    
    public void CreateTaskWithStatusActive()
    {
        Task task = new Task();
        var statusExpected = "active";
        task.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, task.TaskStatus);
    }
    [TestMethod]
    public void CreateTaskWithStatusExpired()
    {
        Task task = new Task();
        var statusExpected = "expired";
        task.TaskStatus = statusExpected;
        Assert.AreEqual(statusExpected, task.TaskStatus);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusEmptyException()
    {
        string taskStatusExpected = "";
        Task task = new Task();
        task.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskStatus = taskStatusExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusNullException()
    {
        string? taskStatusExpected = null;
        Task task = new Task();
        task.TaskPriority = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskStatus = taskStatusExpected));
    }
    [TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskStatusAnotherWordException()
    {
        string taskStatusExpected = "check";
        Task task = new Task();
        task.TaskStatus = taskStatusExpected;
        Assert.ThrowsException<TaskException>((() => task.TaskStatus = taskStatusExpected));
    }
    /*[TestMethod]
    [ExpectedException(typeof(TaskException))]
    public void TaskCommentNullException()
    {
        Task task = new Task ();
        Comment taskCommentNull = null;
        task.TaskComment = taskCommentNull;
        Assert.ThrowsException<TaskException>(() => task.TaskComment = null);
    }*/
}
