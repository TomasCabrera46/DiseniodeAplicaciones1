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
    
}
