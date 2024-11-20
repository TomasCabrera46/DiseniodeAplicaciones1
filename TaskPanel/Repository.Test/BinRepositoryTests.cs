using Microsoft.EntityFrameworkCore;
using Domain;

namespace Repository.Test
{
    [TestClass]
    public class BinRepositoryMemoryTests
    {
        private BinRepositoryMemory _binRepository;
        private SqlContext _context;
        private User _user;
        private User _user2;
        private Bin _bin;
        private Bin _bin2;
        private Bin _updatedBin;
        
        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;
            
            _context = new SqlContext(options);
            _binRepository = new BinRepositoryMemory(_context);
            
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
            
            _user2 = new User
            {
                Id = -2,
                Name = "Jane",
                LastName = "Doe",
                EmailAddress = "jane.doe@example.com",
                Password = "Passw_@123",
                Rol = "administrator",
                DateOfBirth = new DateTime(1990, 1, 1)
            };
            
            _bin = new Bin
            {
                CantAct = 5,
                CantMax = 10,
                UserId = _user.Id
            };
            
            _bin2 = new Bin
            {
                CantAct = 2,
                CantMax = 5,
                UserId = _user2.Id,
                userBin = _user2
            };
            
            _updatedBin = new Bin
            {
                Id = _bin.Id,
                CantAct = 3,
                CantMax = 6,
                UserId = _user.Id
            };
            
            
            _context.Users.Add(_user);
            _context.Users.Add(_user2);
            _context.SaveChanges();
        }

        [TestMethod]
        public void Add_Bin_Should_Add_Bin_To_Repository()
        {
            var result = _binRepository.Add(_bin);
            
            Assert.IsNotNull(result, "The added bin should not be null.");
            Assert.AreEqual(5, result.CantAct, "The CantAct value is incorrect.");
            Assert.AreEqual(10, result.CantMax, "The CantMax value is incorrect.");
            Assert.AreEqual(_user.Id, result.UserId, "The UserId value is incorrect.");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_Bin_Should_Throw_ArgumentNullException_When_Bin_Is_Null()
        {
            _binRepository.Add(null);
        }
        
        [TestMethod]
        public void Remove_Bin_Should_Remove_Bin_From_Repository()
        {
            
            _binRepository.Add(_bin);
            _binRepository.Remove(_bin);
            
            var result = _binRepository.GetList();
            Assert.IsFalse(result.Any(b => b.CantAct == 5 && b.CantMax == 10), "The bin was not removed.");
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Bin_By_Email()
        {
            _binRepository.Add(_bin2);
            
            var result = _binRepository.FindByParameter("jane.doe@example.com");
            
            Assert.IsNotNull(result, "The bin was not found.");
            Assert.AreEqual(2, result.CantAct, "The CantAct value is incorrect.");
            Assert.AreEqual(5, result.CantMax, "The CantMax value is incorrect.");
            Assert.AreEqual(_user2.Id, result.UserId, "The associated user does not match.");
        }
        
        [TestMethod]
        public void GetList_Should_Return_All_Bins()
        {
            _binRepository.Add(_bin);
            _binRepository.Add(_bin2);
            
            var result = _binRepository.GetList();
            
            Assert.AreEqual(2, result.Count, "The number of bins returned is incorrect.");
        }
        
        [TestMethod]
        public void Exists_Should_Return_True_When_Bin_Exists()
        {
            _binRepository.Add(_bin);

            var result = _binRepository.Exists(_bin.Id.ToString());

            Assert.IsTrue(result, "The bin should exist in the repository.");
        }

        [TestMethod]
        public void Exists_Should_Return_False_When_Bin_Does_Not_Exist()
        {
            var result = _binRepository.Exists("9999");

            Assert.IsFalse(result, "The bin should not exist in the repository.");
        }
        
        [TestMethod]
        public void Update_Bin_Should_Modify_Existing_Bin()
        {
            _binRepository.Add(_bin);
            _binRepository.Update(_updatedBin);
            
            var result = _binRepository.GetList().FirstOrDefault(b => b.Id == _bin.Id);
            Assert.IsNotNull(result, "The bin should exist.");
            Assert.AreEqual(5, result.CantAct, "The updated CantAct value is incorrect.");
            Assert.AreEqual(10, result.CantMax, "The updated CantMax value is incorrect.");
        }
        
        [TestMethod]
        public void Clear_Should_Remove_All_Bins_From_Repository()
        {
            _binRepository.Add(_bin);
            _binRepository.Add(_bin2);
            
            _binRepository.Clear();
            
            var result = _binRepository.GetList();
            Assert.AreEqual(0, result.Count, "All bins should be removed.");
        }

    }
}

