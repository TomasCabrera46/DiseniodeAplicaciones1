using Domain;

namespace Repository.Test
{
    [TestClass]
    public class PanelRepositoryMemoryTests
    {
        private PanelRepositoryMemory _panelRepository;

        [TestInitialize]
        public void Setup()
        {
            _panelRepository = new PanelRepositoryMemory();
        }

        // Test para Add
        [TestMethod]
        public void Add_Panel_Should_Add_Panel_To_Repository()
        {
            // Arrange
            var panel = new Panel { PanelName = "Panel A" };

            // Act
            var result = _panelRepository.Add(panel);

            // Assert
            Assert.IsTrue(_panelRepository.GetList().Contains(panel));
            Assert.AreEqual(panel, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_Panel_Should_Throw_ArgumentNullException_When_Panel_Is_Null()
        {
            // Act
            _panelRepository.Add(null);
        }

        // Test para Remove
        [TestMethod]
        public void Remove_Panel_Should_Remove_Panel_From_Repository()
        {
            // Arrange
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);

            // Act
            _panelRepository.Remove(panel);

            // Assert
            Assert.IsFalse(_panelRepository.GetList().Contains(panel));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Remove_Panel_Should_Throw_ArgumentNullException_When_Panel_Is_Null()
        {
            // Act
            _panelRepository.Remove(null);
        }

        // Test para FindByParameter
        [TestMethod]
        public void FindByParameter_Should_Return_Correct_Panel_By_Name()
        {
            // Arrange
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);

            // Act
            var result = _panelRepository.FindByParameter("Panel A");

            // Assert
            Assert.AreEqual(panel, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_PanelName_Is_Empty()
        {
            // Act
            _panelRepository.FindByParameter("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_PanelName_Is_Null()
        {
            // Act
            _panelRepository.FindByParameter(null);
        }

        // Test para Exists
        [TestMethod]
        public void Exists_Should_Return_True_If_Panel_Exists()
        {
            // Arrange
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);

            // Act
            var result = _panelRepository.Exists("Panel A");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Exists_Should_Return_False_If_Panel_Does_Not_Exist()
        {
            // Act
            var result = _panelRepository.Exists("Nonexistent Panel");

            // Assert
            Assert.IsFalse(result);
        }

        // Test para GetList
        [TestMethod]
        public void GetList_Should_Return_All_Panels()
        {
            // Arrange
            var panel1 = new Panel { PanelName = "Panel A" };
            var panel2 = new Panel { PanelName = "Panel B" };
            _panelRepository.Add(panel1);
            _panelRepository.Add(panel2);

            // Act
            var result = _panelRepository.GetList();

            // Assert
            Assert.IsTrue(result.Contains(panel1));
            Assert.IsTrue(result.Contains(panel2));
        }

        // Test para Update
        [TestMethod]
        public void Update_Panel_Should_Update_Existing_Panel()
        {
            // Arrange
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);

            var updatedPanel = new Panel { PanelName = "Panel A", PanelDescription = "Updated Panel A" };

            // Act
            _panelRepository.Update(updatedPanel);

            // Assert
            var result = _panelRepository.FindByParameter("Panel A");
            Assert.AreEqual("Updated Panel A", result.PanelDescription);
        }
    }
}
