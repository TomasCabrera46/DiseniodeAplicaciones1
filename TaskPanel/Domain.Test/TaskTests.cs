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
    /*public void CreateTaskWithTitle()
    {
        Task task = new Task();
        var titleExpected = "Task Title";
        task.Title = titleExpected;
        Assert.AreEqual(titleExpected, task.Title);
    }*/
}

}