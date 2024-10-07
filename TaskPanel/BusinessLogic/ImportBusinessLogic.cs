using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Domain; // Ajusta los namespaces según corresponda
using Repository;
using Task = Domain.Task;

namespace BusinessLogic;

public class ImportBusinessLogic
{
    private readonly IRepository<Panel,string> _panelrepository;
    private readonly IRepository<User,string> _userrepository;

        public ImportBusinessLogic(IRepository<Panel,String> panelRepository, IRepository<User,String> userRepository)
        {
            _panelrepository = panelRepository;
            _userrepository = userRepository;
        }

        public void ImportTasks(string csvFilePath, string userName)
        {
            var logFileName = $"ErroresImport-{userName}.txt";
            var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logFileName);

            var logBuilder = new StringBuilder();
            var errorCount = 0;

            try
            {
                var lines = File.ReadAllLines(csvFilePath);
                
                foreach (var line in lines.Skip(1))
                {
                    var columns = line.Split(',');

                    if (columns.Length != 4)
                    {
                        LogError(logBuilder, line, "Incorrect line format", logFilePath);
                        errorCount++;
                        continue;
                    }

                    var title = columns[0];
                    var description = columns[1];
                    if (!DateTime.TryParseExact(columns[2], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var expirationDate))
                    {
                        LogError(logBuilder, line, "Expiration date not valid", logFilePath);
                        errorCount++;
                        continue;
                    }
                    
                    var panelName = columns[3].Trim();
                    var panel = _panelrepository.FindByParameter(panelName);
                    if (panel == null)
                    {
                        LogError(logBuilder, line, "Panel name not valid", logFilePath);
                        errorCount++;
                        continue;
                    }
                    // Si todos los datos son válidos, crear la tarea
                    var task = new Task
                    {
                        TaskTitle = title,
                        TaskDescription = description,
                        TaskExpirationDate = expirationDate,
                        Panel = panelName,
                        CreatedDate = DateTime.UtcNow
                    };

                    // Aquí se guardaría la tarea en el repositorio (ejemplo)
                    //_taskRepository.AddTask(task);
                }

                // Escribir todos los errores en el log
                if (errorCount > 0)
                {
                    File.WriteAllText(logFilePath, logBuilder.ToString());
                    Console.WriteLine($"Se registraron {errorCount} errores en el archivo de log: {logFileName}");
                }
                else
                {
                    Console.WriteLine("Importación completada exitosamente sin errores.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al procesar la importación: {ex.Message}");
                LogError(logBuilder, string.Empty, $"Error inesperado: {ex.Message}", logFilePath);
                File.WriteAllText(logFilePath, logBuilder.ToString());
            }
        }

        private void LogError(StringBuilder logBuilder, string originalLine, string errorMessage, string logFilePath)
        {
            var logMessage = $"{DateTime.UtcNow.ToString("o")} | Error: {errorMessage} | Línea: {originalLine}";
            logBuilder.AppendLine(logMessage);
        }
    
}