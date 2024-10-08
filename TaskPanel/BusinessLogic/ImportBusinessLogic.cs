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

        public ImportBusinessLogic(IRepository<Panel, string> panelRepository, IRepository<PanelTask, string> panelTaskRepository)
        {
            _panelRepository = panelRepository;
            _panelTaskRepository = panelTaskRepository;
        }
        
        public void ImportTasks(string csvFilePath, string userName, bool hasHeader = true)
{
    var logFileName = $"ErroresImport-{userName}.txt";
    var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logFileName);
    var errorCount = 0;

    try
    {
        // Leemos todas las líneas del archivo
        var lines = File.ReadAllLines(csvFilePath);

        // Si el archivo está vacío, simplemente no hacemos nada
        if (lines.Length == 0)
        {
            Console.WriteLine("El archivo CSV está vacío, no se importaron tareas.");
            return; // No hacemos nada y salimos del método
        }

        // Verificamos que el archivo tiene al menos una línea de datos después del encabezado (si tiene encabezado)
        if ((hasHeader && lines.Length <= 1) || (!hasHeader && lines.Length == 0))
        {
            LogError(string.Empty, "El archivo no contiene datos válidos después del encabezado", logFilePath);
            throw new ImportLogicException("El archivo CSV no tiene datos después del encabezado.");
        }

        // Si tiene encabezado, omitimos la primera línea
        var dataLines = hasHeader ? lines.Skip(1) : lines;

        foreach (var line in dataLines)
        {
            var columns = line.Split(',');

            // Validamos el número de columnas
            if (columns.Length != 4)
            {
                LogError(line, "Número incorrecto de columnas", logFilePath);
                errorCount++;
                continue;
            }

            var title = columns[0].Trim();
            var description = columns[1].Trim();
            var panelName = columns[3].Trim();

            // Validamos la fecha en formato dd/MM/yyyy o yyyy/MM/dd
            if (!DateTime.TryParseExact(columns[2], new[] { "yyyy/MM/dd", "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var expirationDate))
            {
                LogError(line, "Formato de fecha inválido", logFilePath);
                errorCount++;
                continue;
            }

            // Validamos que el panel exista
            var panel = _panelRepository.FindByParameter(panelName);
            if (panel == null)
            {
                LogError(line, $"Panel '{panelName}' no encontrado", logFilePath);
                errorCount++;
                continue;
            }

            // Aseguramos que la lista de tareas no sea null
            if (panel.ListPanelTask == null)
            {
                panel.ListPanelTask = new List<PanelTask>();
            }

            // Validamos si ya existe una tarea con el mismo título en el panel
            var existingTaskInPanel = panel.ListPanelTask.FirstOrDefault(t => t.TaskTitle == title);
            if (existingTaskInPanel != null)
            {
                var errorMsg = $"Ya existe una tarea con el título '{title}' en el panel '{panelName}'";
                LogError(line, errorMsg, logFilePath);
                throw new ImportLogicException(errorMsg);
            }

            // Creamos la nueva tarea
            var task = new PanelTask
            {
                TaskTitle = title,
                TaskPriority = "medium", // Hardcodeado por ahora, pero podría ser dinámico.
                TaskDescription = description,
                Panel = panel,
                TaskExpirationDate = expirationDate,
                TaskStatus = "active" // Hardcodeado a "active", se puede hacer dinámico.
            };

            // Agregar la tarea a la lista de tareas del panel
            panel.ListPanelTask.Add(task);

            // Guardamos la tarea en el repositorio de tareas
            _panelTaskRepository.Add(task);
        }

        // Si hubo errores, los guardamos en el archivo de log
        if (errorCount > 0)
        {
            Console.WriteLine($"Se registraron {errorCount} errores en el archivo de log: {logFileName}");
        }
        else
        {
            Console.WriteLine("Importación completada sin errores.");
        }
    }
    catch (ImportLogicException ex)
    {
        // Lanzamos de nuevo la excepción para que sea capturada por el test
        throw;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error inesperado durante la importación: {ex.Message}");
        LogError(string.Empty, $"Error inesperado: {ex.Message}", logFilePath);
    }
}
        // Método para registrar errores en el log y escribirlos inmediatamente
        private void LogError(string originalLine, string errorMessage, string logFilePath)
        {
            var logMessage = $"{DateTime.UtcNow:O} | Error: {errorMessage} | Línea: {originalLine}";
            File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
        }
    }
}
