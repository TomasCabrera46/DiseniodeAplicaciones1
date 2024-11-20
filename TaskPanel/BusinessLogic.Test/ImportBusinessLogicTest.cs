
using System.Text;
using Domain;
using Repository;
using BusinessLogic.ExceptionBusinessLogic;
using Dtos;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;


namespace BusinessLogic.Test;

[TestClass]
public class ImportBusinessLogicTest
{
    private ImportBusinessLogic _importLogic;
    private IRepository<Panel, string> _panelRepository;
    private IRepository<PanelTask, string> _panelTaskRepository;
    private IRepository<User, string> _userRepository;
    private IRepository<Team, string> _teamRepository;
    private IRepository<Bin, string> _binRepository;
    private IRepository<Epic, int> _epicRepository;

    private PanelBusinessLogic _panelLogic;
    private UsersBusinessLogic _usersLogic;
    private TeamsBusinessLogic _teamLogic;
    private SqlContext _context;

    private User _admin;
    private TeamDto _team;
    private PanelDto _panel;


    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);

        _panelRepository = new PanelRepositoryMemory(_context);
        _panelTaskRepository = new PanelTasksRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _teamRepository = new TeamsRepositoryMemory(_context);
        _binRepository = new BinRepositoryMemory(_context);
        _epicRepository = new EpicRepositoryMemory(_context);

        _usersLogic = new UsersBusinessLogic(_userRepository, _binRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic,
            _userRepository);
        _importLogic = new ImportBusinessLogic(_panelRepository, _panelTaskRepository, _epicRepository);


        _admin = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };
        _userRepository.Add(_admin);

        _team = new TeamDto
        {
            Name = "Team A",
            CreationDate = DateTime.Now,
            Description = "Description",
            MaxUsers = 5,
        };
        List<string> members = new List<string> { "juan.smith@domain.com" };
        _teamLogic.CreateTeamToRepo(_admin, _team, members);

        _panel = new PanelDto
        {
            Name = "Panel X",
            Team = new TeamDto { Name = "Team A" },
            Creator = _admin,
            Description = "description",
            TeamName = "Team A"
        };

        _panelLogic.CreatePanelToTeam(_panel, _admin);

        var epic = new Epic
        {
            Id = 1,
            Title = "Epic 1",
            Description = "Test Epic"
        };
        _epicRepository.Add(epic);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    [ExpectedException(typeof(ImportLogicException))]
    public async Task ImportTasks_EmptyFileThrowsException()
    {
        var csvContent = string.Empty;
        var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        await _importLogic.ImportTasks(csvStream, ".csv", _admin);
    }

    [TestMethod]
    public async Task ImportTasks_InvalidDateInCsv_LogsError()
    {
        var csvContent = "Task 1,Description 1,INVALID_DATE,Panel X,Team A,5,1";
        var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        await Assert.ThrowsExceptionAsync<ImportLogicException>(() =>
            _importLogic.ImportTasks(csvStream, ".csv", _admin));

        var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
        var logFilePath = Path.Combine(projectDirectory, $"ErroresImport-{_admin.Name}.txt");
        Assert.IsTrue(File.Exists(logFilePath));

        var logContent = File.ReadAllText(logFilePath);
        Assert.IsTrue(logContent.Contains("Invalid date format"));
    }

    [TestMethod]
    public async Task ImportTasks_UnsupportedFileFormat_ThrowsException()
    {
        var invalidStream = new MemoryStream(Encoding.UTF8.GetBytes("Invalid file content"));

        await Assert.ThrowsExceptionAsync<ImportLogicException>(() =>
            _importLogic.ImportTasks(invalidStream, ".txt", _admin));
    }

    [TestMethod]
    public async Task ImportTasks_TaskForNonexistentPanel_LogsError()
    {
        var csvContent = "Task 1,Description 1,2024-12-31,Nonexistent Panel,Team A,5,";
        var csvStream = new MemoryStream(Encoding.UTF8.GetBytes(csvContent));

        await Assert.ThrowsExceptionAsync<ImportLogicException>(() =>
            _importLogic.ImportTasks(csvStream, ".csv", _admin));

        var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
        var logFilePath = Path.Combine(projectDirectory, $"ErroresImport-{_admin.Name}.txt");
        Assert.IsTrue(File.Exists(logFilePath));

        var logContent = File.ReadAllText(logFilePath);
        Assert.IsTrue(logContent.Contains("Panel with name 'Nonexistent Panel' and team 'Team A' not found"));
    }

    [TestMethod]
    public async Task ImportTasks_ExcelWithInvalidEpicId_LogsError()
    {
        var excelStream = new MemoryStream();

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Sheet1");
            worksheet.Cells[1, 1].Value = "Task 1";
            worksheet.Cells[1, 2].Value = "Description 1";
            worksheet.Cells[1, 3].Value = "2024-12-31";
            worksheet.Cells[1, 4].Value = "Panel X";
            worksheet.Cells[1, 5].Value = "Team A";
            worksheet.Cells[1, 6].Value = "5";
            worksheet.Cells[1, 7].Value = "999"; // Nonexistent Epic ID
            package.SaveAs(excelStream);
        }

        excelStream.Position = 0;

        await Assert.ThrowsExceptionAsync<ImportLogicException>(() =>
            _importLogic.ImportTasks(excelStream, ".xlsx", _admin));

        var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
        var logFilePath = Path.Combine(projectDirectory, $"ErroresImport-{_admin.Name}.txt");
        Assert.IsTrue(File.Exists(logFilePath));

        var logContent = File.ReadAllText(logFilePath);
        Assert.IsTrue(logContent.Contains("Epic with ID 999 not found"));
    }
}
