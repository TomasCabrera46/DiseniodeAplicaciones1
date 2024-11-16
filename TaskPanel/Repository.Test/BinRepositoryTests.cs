/*namespace Repository.Test
{
    [TestClass]
    public class BinRepositoryMemoryTests
    {
        private BinRepositoryMemory _binRepository;

        [TestInitialize]
        public void Setup()
        {
            _binRepository = new BinRepositoryMemory();
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Add_Bin_Should_Throw_NotImplementedException()
        {
            _binRepository.Add(new Bin());
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Remove_Bin_Should_Throw_NotImplementedException()
        {
            _binRepository.Remove(new Bin());
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void FindByParameter_Should_Throw_NotImplementedException()
        {
            _binRepository.FindByParameter("Bin 1");
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void GetList_Should_Throw_NotImplementedException()
        {
            _binRepository.GetList();
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException()
        {
            _binRepository.Exists("Bin 1");
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Update_Bin_Should_Throw_NotImplementedException()
        {
            _binRepository.Update(new Bin());
        }
    }
}*/