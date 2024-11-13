using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using OfficeOpenXml;
using Repository;

namespace BusinessLogic
{
    public class ImportBusinessLogic
    {
        private readonly IRepository<Panel, string> _panelRepository;
        private readonly IRepository<PanelTask, string> _panelTaskRepository;

        public ImportBusinessLogic(IRepository<Panel, string> panelRepository,
            IRepository<PanelTask, string> panelTaskRepository)
        {
            _panelRepository = panelRepository;
            _panelTaskRepository = panelTaskRepository;
        }

        public async Task ImportTasks(Stream fileStream, string fileExtension, User loggedUser)
        {
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var logFileName = $"ErroresImport-{loggedUser.Name}.txt";
            var logFilePath = Path.Combine(projectDirectory, logFileName);
            int errorCount = 0;

            if (fileExtension == ".csv")
            {
                errorCount = await ImportFromCsv(fileStream, logFilePath);
            }
            else if (fileExtension == ".xlsx")
            {
                using var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                errorCount = ImportFromExcel(memoryStream, logFilePath);
            }
            else
            {
                throw new ImportLogicException("Formato de archivo no soportado. Solo se permiten archivos .csv y .xlsx.");
            }

            if (errorCount > 0)
            {
                throw new ImportLogicException($"{errorCount} errores fueron registrados en el archivo de log: {logFileName}");
            }
        }
        public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
        {
            var panels = _panelRepository.GetList();

            return panels.FirstOrDefault(p =>
                p.Team != null && 
                !string.IsNullOrEmpty(p.Team.TeamName) && 
                p.PanelName != null && 
                p.Team.TeamName.ToLower() == teamOriginal.ToLower() &&
                p.PanelName.ToLower() == nameOriginal.ToLower());
        }

        private async Task<int> ImportFromCsv(Stream fileStream, string logFilePath)
        {
            int errorCount = 0;

            using var reader = new StreamReader(fileStream);
            var lines = new List<string>();
            string? line;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                lines.Add(line);
            }

            for (int i = 0; i < lines.Count; i++)
            {
                var columns = lines[i].Split(',');

                if (columns.Length < 5)
                {
                    LogError(lines[i], "Número incorrecto de columnas", logFilePath);
                    errorCount++;
                    continue;
                }

                string title = columns[0].Trim();
                string description = columns[1].Trim();
                string expirationDateText = columns[2].Trim();
                string panelName = columns[3].Trim();
                string teamName = columns[4].Trim();

                if (!DateTime.TryParseExact(expirationDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expirationDate))
                {
                    LogError(lines[i], "Formato de fecha inválido", logFilePath);
                    errorCount++;
                    continue;
                }
                
                var panel = FindByTwoParameters(teamName, panelName);
                if (panel == null)
                {
                    LogError(line, $"Panel con nombre '{panelName}' y equipo '{teamName}' no encontrado", logFilePath);
                    errorCount++;
                    continue;
                }
                
                /*Epic epic = null;
                if (!string.IsNullOrEmpty(epicIdText) && int.TryParse(epicIdText, out int epicId))
                {
                    epic = FindEpicById(epicId); // Asume que existe un método FindEpicById para buscar la épica
                    if (epic == null)
                    {
                        LogError(line, $"Épica con ID {epicId} no encontrada", logFilePath);
                        errorCount++;
                        continue;
                    }
                }*/

                var task = new PanelTask
                {
                    TaskTitle = title,
                    TaskPriority = "medium",
                    TaskDescription = description,
                    Panel = panel,
                    TaskExpirationDate = expirationDate,
                    TaskStatus = "active"
                    //Epic = epic
                };

                _panelTaskRepository.Add(task);
            }

            return errorCount;
        }

        private int ImportFromExcel(Stream fileStream, string logFilePath)
        {
            int errorCount = 0;

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets[0];

            if (worksheet.Dimension == null)
            {
                var errorMsg = $"{DateTime.UtcNow:O}: El archivo .xlsx está vacío.";
                LogError(string.Empty, errorMsg, logFilePath);
                throw new ImportLogicException("El archivo .xlsx está vacío, no se importaron tareas.");
            }

            for (int row = 1; row <= worksheet.Dimension.End.Row; row++)
            {
                string title = worksheet.Cells[row, 1].Text.Trim();
                string description = worksheet.Cells[row, 2].Text.Trim();
                string expirationDateText = worksheet.Cells[row, 3].Text.Trim();
                string panelName = worksheet.Cells[row, 4].Text.Trim();
                string teamName = worksheet.Cells[row, 5].Text.Trim();
                //string epicIdText = worksheet.Cells[row, 6].Text.Trim();

                if (!DateTime.TryParseExact(expirationDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expirationDate))
                {
                    LogError($"Fila {row}", "Formato de fecha inválido", logFilePath);
                    errorCount++;
                    continue;
                }
                
                /*Epic epic = null;
                if (!string.IsNullOrEmpty(epicIdText) && int.TryParse(epicIdText, out int epicId))
                {
                    epic = FindEpicById(epicId); // Asume que existe un método FindEpicById para buscar la épica
                    if (epic == null)
                    {
                        LogError($"Fila {row}", $"Épica con ID {epicId} no encontrada", logFilePath);
                        errorCount++;
                        continue;
                    }
                }*/
                var panel = FindByTwoParameters(teamName, panelName);
                if (panel == null)
                {
                    LogError($"Fila {row}", $"Panel con nombre '{panelName}' y equipo '{teamName}' no encontrado", logFilePath);
                    errorCount++;
                    continue;
                }

                var task = new PanelTask
                {
                    TaskTitle = title,
                    TaskPriority = "medium",
                    TaskDescription = description,
                    Panel = panel,
                    TaskExpirationDate = expirationDate,
                    TaskStatus = "active"
                    //Epic = epic
                };

                _panelTaskRepository.Add(task);
            }

            return errorCount;
        }

        private void LogError(string source, string message, string logFilePath)
        {
            File.AppendAllText(logFilePath, $"Error en '{source}': {message}{Environment.NewLine}");
        }
    }
}





/*using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using OfficeOpenXml;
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

        public void ImportTasks(string[] lines, User loggedUser)
        {
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var logFileName = $"ErrorsImport-{loggedUser.Name}.txt";
            var logFilePath = Path.Combine(projectDirectory, logFileName);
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

                    if (panel.Tasks == null)
                    {
                        panel.Tasks = new List<PanelTask>();
                    }

                    var existingTaskInPanel = panel.Tasks.FirstOrDefault(t => t.TaskTitle == title);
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

                    panel.Tasks.Add(task);  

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
}*/



/*using System;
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

        public void ImportTasks(string[] lines, User loggedUser)
        {
            var projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName;
            var logFileName = $"ErrorsImport-{loggedUser.Name}.txt";
            var logFilePath = Path.Combine(projectDirectory, logFileName);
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

                    if (panel.Tasks == null)
                    {
                        panel.Tasks = new List<PanelTask>();
                    }

                    var existingTaskInPanel = panel.Tasks.FirstOrDefault(t => t.TaskTitle == title);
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

                    panel.Tasks.Add(task);  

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
}*/