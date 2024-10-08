using BusinessLogic;
using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository;
using System;
using System.IO;
using System.Linq;
using BusinessLogic.ExceptionBusinessLogic;
using System.Collections.Generic;

namespace BusinessLogic.Test
{
    [TestClass]
    public class ImportBusinessLogicTest
    {
        private ImportBusinessLogic _importLogic;
        private IRepository<Panel, string> _panelRepository;
        private IRepository<PanelTask, string> _panelTaskRepository;

        [TestInitialize]
        public void Setup()
        {
            _panelRepository = new PanelRepositoryMemory();
            _panelTaskRepository = new PanelTasksRepositoryMemory();

            _importLogic = new ImportBusinessLogic(_panelRepository, _panelTaskRepository);
            
            // Insertamos un panel inicial en el repositorio para que pueda ser usado en los tests
            var initialPanel = new Panel { PanelName = "Panel1", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(initialPanel);
        }

        // Test para archivo válido: Se deben importar correctamente las tareas
        [TestMethod]
        public void ImportTasks_ValidFile_ShouldImportSuccessfully()
        {
            // Crear un archivo CSV temporal con tareas válidas
            var csvFilePath = Path.GetTempFileName();
            File.WriteAllText(csvFilePath, "TaskTitle,TaskDescription,2024-12-31,Panel1\n" +
                                           "Task 1,Description 1,2024-12-31,Panel1\n" +
                                           "Task 2,Description 2,2024-12-31,Panel1");

            // Ejecutar la lógica de importación
            _importLogic.ImportTasks(csvFilePath, "testUser");

            // Verificar que se hayan importado correctamente las tareas
            var importedTasks = _panelTaskRepository.GetList();
            Assert.AreEqual(2, importedTasks.Count(), "Se esperaba que se importaran 2 tareas.");

            // Verificar la primera tarea
            var task1 = importedTasks.FirstOrDefault(t => t.TaskTitle == "Task 1");
            Assert.IsNotNull(task1, "Task 1 no fue importada.");
            Assert.AreEqual("Description 1", task1.TaskDescription);
            Assert.AreEqual(new DateTime(2024, 12, 31), task1.TaskExpirationDate);

            // Verificar la segunda tarea
            var task2 = importedTasks.FirstOrDefault(t => t.TaskTitle == "Task 2");
            Assert.IsNotNull(task2, "Task 2 no fue importada.");
            Assert.AreEqual("Description 2", task2.TaskDescription);
            Assert.AreEqual(new DateTime(2024, 12, 31), task2.TaskExpirationDate);

            // Eliminar archivo temporal
            File.Delete(csvFilePath);
        }
        
        [TestMethod]
        public void ImportTasks_FileWithOnlyHeader_ShouldThrowException()
        {
            // Escenario 1: El archivo CSV solo tiene encabezado, sin datos
            var csvFilePathWithHeaderOnly = Path.GetTempFileName();
            File.WriteAllText(csvFilePathWithHeaderOnly, "TaskTitle,TaskDescription,ExpirationDate,Panel\n");

            // Ejecutar la lógica de importación y esperar la excepción
            var exception = Assert.ThrowsException<ImportLogicException>(() => _importLogic.ImportTasks(csvFilePathWithHeaderOnly, "testUser"));
            Assert.AreEqual("El archivo CSV no tiene datos después del encabezado.", exception.Message);

            // Verificar que el archivo de log exista y contenga el error esperado
            var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErroresImport-testUser.txt");
            Assert.IsTrue(File.Exists(logFilePath), "El archivo de log no se creó.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("El archivo no contiene datos válidos después del encabezado"), 
                $"El contenido del log no contiene el mensaje esperado. Log: {logContent}");

            // Eliminar archivos temporales
            File.Delete(csvFilePathWithHeaderOnly);
            File.Delete(logFilePath);
        }

        // Test para panel inválido: Se debe registrar un error en el archivo de log
        [TestMethod]
        public void ImportTasks_InvalidPanel_ShouldLogErrorWithoutException()
        {
            // Escenario: El archivo CSV contiene una tarea válida pero el panel 'InvalidPanel' no existe
            var csvFilePathWithInvalidPanel = Path.GetTempFileName();
    
            // El archivo contiene una tarea válida, pero el panel 'InvalidPanel' no existe
            File.WriteAllText(csvFilePathWithInvalidPanel, "Task 1,Description 1,2024-12-31,InvalidPanel\n");

            // Ejecutar la lógica de importación, indicando que no hay encabezado en el archivo CSV
            _importLogic.ImportTasks(csvFilePathWithInvalidPanel, "testUser", hasHeader: false);

            // Verificar que el archivo de log exista y contenga el error esperado por el panel no válido
            var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErroresImport-testUser.txt");
            Assert.IsTrue(File.Exists(logFilePath), "El archivo de log no se creó.");

            var logContent = File.ReadAllText(logFilePath);
            Assert.IsTrue(logContent.Contains("Panel 'InvalidPanel' no encontrado"), 
                $"El contenido del log no contiene el mensaje esperado. Log: {logContent}");

            // Eliminar archivos temporales
            File.Delete(csvFilePathWithInvalidPanel);
            File.Delete(logFilePath);
        }

        // Test para archivo vacío: No debería importar nada ni generar errores
        [TestMethod]
        public void ImportTasks_EmptyFile_ShouldDoNothing()
        {
            // Crear un archivo CSV temporal vacío
            var csvFilePath = Path.GetTempFileName();

            // Ejecutar la lógica de importación
            _importLogic.ImportTasks(csvFilePath, "testUser");

            // Verificar que no se haya importado ninguna tarea
            var importedTasks = _panelTaskRepository.GetList();
            Assert.AreEqual(0, importedTasks.Count(), "No se esperaba ninguna tarea importada para un archivo vacío.");

            // Eliminar archivo temporal
            File.Delete(csvFilePath);
        }

        // Test para título duplicado: Se debe lanzar una excepción
        [TestMethod]
        [ExpectedException(typeof(ImportLogicException))]
        public void ImportTasks_DuplicateTaskTitle_ShouldThrowException()
        {
            // Crear el panel y asegurarse de que la lista de tareas del panel está inicializada
            var existingPanel = new Panel { PanelName = "Panel1", ListPanelTask = new List<PanelTask>() };
            _panelRepository.Add(existingPanel);

            // Insertar una tarea existente con el mismo título en el panel
            var existingTask = new PanelTask
            {
                TaskTitle = "Task 1",
                TaskDescription = "Description 1",
                TaskExpirationDate = new DateTime(2024, 12, 31),
                TaskPriority = "medium",
                TaskStatus = "active",
                Panel = existingPanel
            };
    
            // Asegurarse de que la tarea se agrega tanto al repositorio como a la lista del panel
            _panelTaskRepository.Add(existingTask);
            existingPanel.ListPanelTask.Add(existingTask);  // Agregar la tarea a la lista del panel

            // Verificar que la tarea se ha añadido correctamente al panel
            Assert.IsTrue(existingPanel.ListPanelTask.Any(t => t.TaskTitle == "Task 1"),
                "La tarea original no fue añadida al panel.");

            // Crear un archivo CSV temporal con una tarea duplicada
            var csvFilePath = Path.GetTempFileName();
            File.WriteAllText(csvFilePath,
                "TaskTitle,TaskDescription,2024-12-31,Panel1\n" +
                "Task 1,Description 2,2024-12-31,Panel1"); // Tarea duplicada

            // Verificar que se arroje la excepción de tarea duplicada
            Assert.ThrowsException<ImportLogicException>(() =>
            {
                _importLogic.ImportTasks(csvFilePath, "testUser");
            });

            // Eliminar archivo temporal
            File.Delete(csvFilePath);
        }
    }
}
