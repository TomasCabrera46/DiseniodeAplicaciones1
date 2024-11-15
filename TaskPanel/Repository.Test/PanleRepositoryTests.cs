/*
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

        [TestMethod]
        public void Add_Panel_Should_Add_Panel_To_Repository()
        {
            var panel = new Panel { PanelName = "Panel A" };
            var result = _panelRepository.Add(panel);
            Assert.IsTrue(_panelRepository.GetList().Contains(panel));
            Assert.AreEqual(panel, result);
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
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);
            var result = _panelRepository.FindByParameter("Panel A");
            Assert.AreEqual(panel, result);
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
            var panel1 = new Panel { PanelName = "Panel A" };
            var panel2 = new Panel { PanelName = "Panel B" };
            _panelRepository.Add(panel1);
            _panelRepository.Add(panel2);
            var result = _panelRepository.GetList();
            Assert.IsTrue(result.Contains(panel1));
            Assert.IsTrue(result.Contains(panel2));
        }

        [TestMethod]
        public void Update_Panel_Should_Update_Existing_Panel()
        {
            var panel = new Panel { PanelName = "Panel A" };
            _panelRepository.Add(panel);
            var updatedPanel = new Panel { PanelName = "Panel A", PanelDescription = "Updated Panel A" };
            _panelRepository.Update(updatedPanel);
            var result = _panelRepository.FindByParameter("Panel A");
            Assert.AreEqual("Updated Panel A", result.PanelDescription);
        }
    }
}
*/

