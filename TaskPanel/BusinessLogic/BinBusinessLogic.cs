using Domain;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<Bin,string> _binRepository;


    public BinBusinessLogic(IRepository<Bin, string> binRepository)
    {
        _binRepository = binRepository;
    }
    
    public string AddPanelToBin(Panel panel, User user)
    {
        string ret = string.Empty;
        
        if (user.BinUser.CantAct < 10)
        {
            user.BinUser.AddPanel(panel);
            user.BinUser.CantAct++;
            ret = "Panel added to the recycle bin.";
        }
        else
        {
            ret = "Maximum capacity reached. The panel will be permanently deleted.";
        }

        return ret;
    }

    public string AddTaskToBin(PanelTask task,User user)
    {
        string ret = string.Empty;

        if (user.BinUser.CantAct < 10)
        {
            user.BinUser.AddTask(task);
            user.BinUser.CantAct++;
            ret = "Task added to the recycle bin.";
        }
        else
        {
            ret = "Maximum capacity reached. The task will be permanently deleted.";
        }
        return ret;
    }

    public string DeletePanel(Panel panel, User user)
    {
        string ret = string.Empty;

        if (user.BinUser.Panels.Contains(panel))
        {
            user.BinUser.RemovePanel(panel);  
            user.BinUser.CantAct--;
            ret = "Panel removed from the recycle bin.";
        }
        else
        {
            ret = "Panel not found in the recycle bin.";
        }

        return ret;
    }

    public string DeleteTask(PanelTask task, User user)
    {
        string ret = string.Empty;

        if (user.BinUser.Tasks.Contains(task))
        {
            user.BinUser.RemoveTask(task);  
            user.BinUser.CantAct--;
            ret = "Task removed from the recycle bin.";
        }
        else
        {
            ret = "Task not found in the recycle bin.";
        }

        return ret;
    }
    
    
}