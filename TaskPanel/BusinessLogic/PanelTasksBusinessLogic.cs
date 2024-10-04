using Domain;
using Repository;

namespace BusinessLogic;

public class PanelTasksBusinessLogic
{
    private readonly IRepository<PanelTask,string> _taskrepository;
    private readonly PanelBusinessLogic _teamBusinessLogic;
}