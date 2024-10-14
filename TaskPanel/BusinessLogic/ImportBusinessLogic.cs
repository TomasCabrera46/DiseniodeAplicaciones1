using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;

namespace BusinessLogic
{
    public class ImportBusinessLogic
    {
        private readonly IRepository<Panel, string> _panelRepository;
        private readonly IRepository<PanelTask, string> _panelTaskRepository;
        private readonly PanelBusinessLogic _panelBusinessLogic;

        public ImportBusinessLogic(IRepository<Panel, string> panelRepository,
            IRepository<PanelTask, string> panelTaskRepository, PanelBusinessLogic panelBusinessLogic)
        {
            _panelRepository = panelRepository;
            _panelTaskRepository = panelTaskRepository;
            _panelBusinessLogic = panelBusinessLogic;
        }

        public void ImportTasks2(string[] lines, User loggedUser)
        {
            Console.WriteLine($"entre");
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var logFileName = $"ErrorsImport-{loggedUser.Name}.txt";
            Console.WriteLine($"pd:{projectDirectory}");
            var logFilePath = Path.Combine(projectDirectory, logFileName);
            Console.WriteLine($"path:{logFilePath}");
            if (!lines.Any())
            {
                var errorMsg = $"{DateTime.Now}: Imported file empty.";
                LogError(string.Empty, errorMsg, logFilePath);
                throw new ImportLogicException("The CSV file is empty, no tasks were imported.");
            }

            int errorCount = 0;
            try
            {
                foreach (var line in lines)
                {
                    var columns = line.Split(',');

                    if (columns.Length != 5)
                    {
                        LogError(line, "Wrong number of columns", logFilePath);
                        errorCount++;
                        continue;
                    }

                    string title = columns[0].Trim();
                    string description = columns[1].Trim();
                    string panelName = columns[3].Trim();
                    string panelTeamName = columns[4].Trim();

                    if (!DateTime.TryParseExact(columns[2], new[] { "yyyy-MM-dd" }, CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out var expirationDate))
                    {
                        LogError(line, "Invalid date format", logFilePath);
                        errorCount++;
                        continue;
                    }

                    var panel = _panelBusinessLogic.FindByTwoParameters(panelTeamName, panelName);
                    if (panel == null)
                    {
                        LogError(line, $"Panel '{panelName}' not found", logFilePath);
                        errorCount++;
                        continue;
                    }

                    if (panel.ListPanelTask == null)
                    {
                        panel.ListPanelTask = new List<PanelTask>();
                    }

                    var existingTaskInPanel = panel.ListPanelTask.FirstOrDefault(t => t.TaskTitle == title);
                    if (existingTaskInPanel != null)
                    {
                        var errorMsg = $"A task with title '{title}' already exists in panel '{panelName}'";
                        LogError(line, errorMsg, logFilePath);
                        throw new ImportLogicException(errorMsg);
                    }

                    var task = new PanelTask
                    {
                        TaskTitle = title,
                        TaskPriority = "medium",
                        TaskDescription = description,
                        Panel = panel,
                        TaskExpirationDate = expirationDate,
                        TaskStatus = "active"
                    };

                    panel.ListPanelTask.Add(task);

                    _panelTaskRepository.Add(task);
                }

                if (errorCount > 0)
                {
                    Console.WriteLine($"{errorCount} errors were logged in log file: {logFileName}");
                    throw new ImportLogicException($"{errorCount} errors were logged in log file: {logFileName}");
                }
            }
            catch (Exception ex)
            {
                LogError(string.Empty, $"Unexpected error: {ex.Message}", logFilePath);
                throw new ImportLogicException($"Unexpected error during import: {ex.Message}");
            }
        }

        public void ImportTasks(string csvFilePath, User loggedUser /*, bool hasHeader = true*/)
        {
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var logFileName = $"ErrorsImport-{loggedUser.Name}.txt";
            var logFilePath = Path.Combine(projectDirectory, logFileName);
            var errorCount = 0;
            try
            {
                var lines = File.ReadAllLines(csvFilePath);

                if (lines.Length == 0)
                {
                    var errorMsg = $"{DateTime.Now}: Imported file empty.";
                    LogError(string.Empty, errorMsg, logFilePath);
                    Console.WriteLine("The CSV file is empty, no tasks were imported.");
                    return;
                }

                /*if ((hasHeader && lines.Length <= 1) || (!hasHeader && lines.Length == 0))
                {
                    LogError(string.Empty, "The file does not contain valid data after the header", logFilePath);
                    throw new ImportLogicException("The CSV file has no data after the header.");
                }*/

                var dataLines = lines;

                foreach (var line in dataLines)
                {
                    var columns = line.Split(',');

                    if (columns.Length != 4)
                    {
                        LogError(line, "Wrong number of columns", logFilePath);
                        errorCount++;
                        continue;
                    }

                    var title = columns[0].Trim();
                    var description = columns[1].Trim();
                    var panelName = columns[3].Trim();

                    if (!DateTime.TryParseExact(columns[2], new[] { "yyyy-MM-dd" }, CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out var expirationDate))
                    {
                        LogError(line, "Invalid date format", logFilePath);
                        errorCount++;
                        continue;
                    }

                    var panel = _panelRepository.FindByParameter(panelName);
                    if (panel == null)
                    {
                        LogError(line, $"Panel '{panelName}' not found", logFilePath);
                        errorCount++;
                        continue;
                    }

                    if (panel.ListPanelTask == null)
                    {
                        panel.ListPanelTask = new List<PanelTask>();
                    }

                    var existingTaskInPanel = panel.ListPanelTask.FirstOrDefault(t => t.TaskTitle == title);
                    if (existingTaskInPanel != null)
                    {
                        var errorMsg = $"A task with title '{title}' already exists in panel '{panelName}'";
                        LogError(line, errorMsg, logFilePath);
                        throw new ImportLogicException(errorMsg);
                    }

                    var task = new PanelTask
                    {
                        TaskTitle = title,
                        TaskPriority = "medium",
                        TaskDescription = description,
                        Panel = panel,
                        TaskExpirationDate = expirationDate,
                        TaskStatus = "active"
                    };

                    panel.ListPanelTask.Add(task);

                    _panelTaskRepository.Add(task);
                }

                if (errorCount > 0)
                {
                    Console.WriteLine($"{errorCount} errors were logged in log file: {logFileName}");
                    throw new ImportLogicException($"{errorCount} errors were logged in log file: {logFileName}");
                }
            }
            catch (Exception ex)
            {
                LogError(string.Empty, $"Unexpected error: {ex.Message}", logFilePath);
                throw new ImportLogicException($"Unexpected error during import: {ex.Message}");
            }
        }

        private void LogError(string originalLine, string errorMessage, string logFilePath)
        {
            var logMessage = $"{DateTime.UtcNow:O} | Error: {errorMessage} | Línea: {originalLine}";
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
        }
    }
}