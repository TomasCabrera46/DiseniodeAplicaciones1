using System.Globalization;
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using OfficeOpenXml;
using Repository;

namespace BusinessLogic;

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
        var errorCount = 0;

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
            throw new ImportLogicException(
                $"{errorCount} errores fueron registrados en el archivo de log: {logFileName}");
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
        var errorCount = 0;

        using var reader = new StreamReader(fileStream);
        var lines = new List<string>();
        string? line;

        while ((line = await reader.ReadLineAsync()) != null) lines.Add(line);

        for (var i = 0; i < lines.Count; i++)
        {
            var columns = lines[i].Split(',');

            if (columns.Length < 6)
            {
                LogError(lines[i], "Número incorrecto de columnas", logFilePath);
                errorCount++;
                continue;
            }

            var title = columns[0].Trim();
            var description = columns[1].Trim();
            var expirationDateText = columns[2].Trim();
            var panelName = columns[3].Trim();
            var teamName = columns[4].Trim();
            int estimatedTime = int.Parse(columns[5].Trim());
            //int epicId = columns[6].Trim();

            if (!DateTime.TryParseExact(expirationDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var expirationDate))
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
                TaskStatus = "active",
                EstimateTime = estimatedTime,
                //Epic = epic
            };

            _panelTaskRepository.Add(task);
        }

        return errorCount;
    }

    private int ImportFromExcel(Stream fileStream, string logFilePath)
    {
        var errorCount = 0;

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage(fileStream);
        var worksheet = package.Workbook.Worksheets[0];

        if (worksheet.Dimension == null)
        {
            var errorMsg = $"{DateTime.UtcNow:O}: El archivo .xlsx está vacío.";
            LogError(string.Empty, errorMsg, logFilePath);
            throw new ImportLogicException("El archivo .xlsx está vacío, no se importaron tareas.");
        }

        for (var row = 1; row <= worksheet.Dimension.End.Row; row++)
        {
            var title = worksheet.Cells[row, 1].Text.Trim();
            var description = worksheet.Cells[row, 2].Text.Trim();
            var expirationDateText = worksheet.Cells[row, 3].Text.Trim();
            var panelName = worksheet.Cells[row, 4].Text.Trim();
            var teamName = worksheet.Cells[row, 5].Text.Trim();
            int estimatedTime = int.Parse(worksheet.Cells[row, 6].Text.Trim());
            //int epicId = int.Parse(worksheet.Cells[row, 7].Text.Trim());

            if (!DateTime.TryParseExact(expirationDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var expirationDate))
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
                LogError($"Fila {row}", $"Panel con nombre '{panelName}' y equipo '{teamName}' no encontrado",
                    logFilePath);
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
                TaskStatus = "active",
                EstimateTime = estimatedTime,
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
