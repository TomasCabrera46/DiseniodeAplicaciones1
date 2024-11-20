
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository.Test
{
    [TestClass]
    public class EpicRepositoryMemoryTests
    {
        private EpicRepositoryMemory _epicRepository;
        private PanelRepositoryMemory _panelRepository;
        private SqlContext _context;
        private User _admin;


        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            _epicRepository = new EpicRepositoryMemory(_context);

            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _admin = new User
            {
                Id = -1,
                Name = "John",
                LastName = "Doe",
                EmailAddress = "john.doe@example.com",
                Password = "Passw_@123",
                Rol = "administrator",
                DateOfBirth = new DateTime(1990, 1, 1)
            };
        }
        
        [TestMethod]
        public void Add_ShouldAddEpicToDatabase()
        {
            var epic = new Epic
            {
                Id = 1,
                Title = "Test Epic",
                Description = "This is a test epic.",
                ExpirationDate = DateTime.Today.AddDays(7),
                Priority = "High",
                Panel = new Panel
                {
                    Id = 1,
                    PanelName = "Test Panel"
                }
            };

            _epicRepository.Add(epic);

            var result = _context.Epics.FirstOrDefault(e => e.Id == 1);
            Assert.IsNotNull(result);
            Assert.AreEqual("Test Epic", result.Title);
        }
        [TestMethod]
        public void Remove_ShouldRemoveEpicFromDatabase()
        {
            var epic = new Epic
            {
                Id = 2,
                Title = "Epic to Remove",
                Panel = new Panel { Id = 1, PanelName = "Panel for Remove" }
            };

            _epicRepository.Add(epic);
            _epicRepository.Remove(epic);

            var result = _context.Epics.FirstOrDefault(e => e.Id == 2);
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void Exists_ShouldReturnTrueIfEpicExistsByName()
        {
            var epic = new Epic
            {
                Id = 4,
                Title = "Existing Epic",
                Panel = new Panel { Id = 1, PanelName = "Exists Panel" }
            };

            _epicRepository.Add(epic);
            
            var exists = _epicRepository.Exists("Existing Epic");

            Assert.IsTrue(exists);
        }
        
        [TestMethod]
        public void ExistsInt_ShouldReturnTrueIfEpicExistsByName()
        {
            var epic = new Epic
            {
                Id = 4,
                Title = "Existing Epic",
                Panel = new Panel { Id = 1, PanelName = "Exists Panel" }
            };

            _epicRepository.Add(epic);
            
            var exists = _epicRepository.Exists(4);

            Assert.IsTrue(exists);
        }
        
        [TestMethod]
        public void FindByParameter_NotNull()
        {
            var epic = new Epic
            {
                Id = 4,
                Title = "Existing Epic",
                Panel = new Panel { Id = 1, PanelName = "Exists Panel" }
            };

            _epicRepository.Add(epic);
            
            Epic epicBack = _epicRepository.FindByParameter(4);
            Assert.IsNotNull(epicBack);
        }
        
    }
}