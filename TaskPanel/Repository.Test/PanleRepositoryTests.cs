using Microsoft.EntityFrameworkCore;
using Domain;

namespace Repository.Test
{
    [TestClass]
    public class PanelRepositoryMemoryTests
    {
        private PanelRepositoryMemory _panelRepository;
        private SqlContext _context;
        private User _user;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            _panelRepository = new PanelRepositoryMemory(_context);
            
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            
            _user = new User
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
        public void Add_Panel_Should_Add_Panel_To_Repository()
        {
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();
            
            _context.Users.Add(_user);
            _context.SaveChanges();
            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                CreatorUser = _user,
                Team = team
            };
            var result = _panelRepository.Add(panel);
            var retrievedPanel = _panelRepository.GetList().FirstOrDefault(p => p.PanelName == panel.PanelName);
            Assert.IsNotNull(retrievedPanel, "Panel not found in repository.");
            Assert.AreEqual(panel.PanelName, retrievedPanel?.PanelName, "Panel names do not match.");
            Assert.AreEqual(panel.PanelName, result.PanelName, "Returned panel does not match the added panel.");
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_Panel_Should_Throw_ArgumentNullException_When_Panel_Is_Null()
        {
            _panelRepository.Add(null);
        }

        [TestMethod]
        public void Remove_Panel_Should_Remove_Panel_From_Repository()
        {
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);
            _panelRepository.Remove(panel);
            Assert.IsFalse(_panelRepository.GetList().Contains(panel));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Remove_Panel_Should_Throw_ArgumentNullException_When_Panel_Is_Null()
        {
            _panelRepository.Remove(null);
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Correct_Panel_By_Name()
        {
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();
            
            _context.Users.Add(_user);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                CreatorUser = _user,
                Team = team
            };
            _panelRepository.Add(panel);
            var result = _panelRepository.FindByParameter("Panel A");
            Assert.IsNotNull(result, "Panel not found in repository.");
            Assert.AreEqual(panel.PanelName, result.PanelName, "Panel names do not match.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_PanelName_Is_Empty()
        {
            _panelRepository.FindByParameter("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_PanelName_Is_Null()
        {
            _panelRepository.FindByParameter(null);
        }

        [TestMethod]
        public void Exists_Should_Return_True_If_Panel_Exists()
        {
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);
            var result = _panelRepository.Exists("Panel A");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Exists_Should_Return_False_If_Panel_Does_Not_Exist()
        {
            var result = _panelRepository.Exists("Nonexistent Panel");
            Assert.IsFalse(result);
        }
        
        
        [TestMethod]
        public void GetList_Should_Return_All_Panels()
        {
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();
            
            _context.Users.Add(_user);
            _context.SaveChanges();

            var panel1 = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                CreatorUser = _user,
                Team = team
            };

            var panel2 = new Panel
            {
                PanelName = "Panel B",
                PanelDescription = "Description B",
                CreatorUser = _user,
                Team = team
            };

            _panelRepository.Add(panel1);
            _panelRepository.Add(panel2);

            // Act
            var result = _panelRepository.GetList();

            // Assert
            Assert.IsTrue(result.Contains(panel1), "Panel A not found in repository.");
            Assert.IsTrue(result.Contains(panel2), "Panel B not found in repository.");
        }

        [TestMethod]
        public void Update_Panel_Should_Update_Existing_Panel()
        {
            // Arrange
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();
            
            _context.Users.Add(_user);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                CreatorUser = _user,
                Team = team
            };
            _panelRepository.Add(panel);

            var updatedPanel = new Panel
            {
                Id = panel.Id, // Asegura que se use el Id del panel existente
                PanelName = "Panel A",
                PanelDescription = "Updated Description A",
                TeamId = panel.TeamId
            };

            // Act
            _panelRepository.Update(updatedPanel);

            // Assert
            var result = _panelRepository.FindByParameter("Panel A");
            Assert.IsNotNull(result, "Updated panel not found.");
            Assert.AreEqual("Updated Description A", result.PanelDescription, "Panel description was not updated.");
        }
    }
}


