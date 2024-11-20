using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository.Test
{
    [TestClass]
    public class UserRepositoryMemoryTests
    {
        private UserRepositoryMemory _userRepository;
        private SqlContext _context;
        private User _user;
        private User _user2;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);

            _userRepository = new UserRepositoryMemory(_context);

            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _user = new User
            {
                Id = -1,
                Name = "John",
                LastName = "Doe",
                EmailAddress = "john.doe@example.com",
                Password = "Passw_@123",
                Rol = "user",
                DateOfBirth = new DateTime(1990, 1, 1)
            };

            _user2 = new User
            {
                Id = -2,
                Name = "Pepe",
                LastName = "Doe",
                EmailAddress = "pepe.doe@example.com",
                Password = "Passw_@123",
                Rol = "user",
                DateOfBirth = new DateTime(1990, 1, 1)
            };
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Correct_User_By_Email()
        {
            _userRepository.Add(_user);
            var result = _userRepository.FindByParameter("JOHN.DOE@EXAMPLE.COM");
            Assert.IsNotNull(result, "User with the specified email was not found.");
            Assert.AreEqual(_user.EmailAddress, result.EmailAddress, "User email does not match.");
            Assert.AreEqual(_user.Name, result.Name, "User name does not match.");
            Assert.AreEqual(_user.LastName, result.LastName, "User last name does not match.");
            Assert.AreEqual(_user.Rol, result.Rol, "User role does not match.");
            Assert.AreEqual(_user.DateOfBirth, result.DateOfBirth, "User date of birth does not match.");
        }

        [TestMethod]
        public void Remove_User_Should_Remove_User_From_Repository()
        {
            _userRepository.Add(_user);
            _userRepository.Remove(_user);
            var users = _userRepository.GetList();
            Assert.IsFalse(users.Contains(_user), "The user was not removed correctly from the repository.");
        }

        [TestMethod]
        public void Update_User_Should_Update_Existing_User()
        {
            _userRepository.Add(_user);
            var updatedUser = new User
            {
                Id = _user.Id,
                Name = "John Updated",
                LastName = _user.LastName,
                EmailAddress = _user.EmailAddress,
                Password = _user.Password,
                Rol = _user.Rol,
                DateOfBirth = _user.DateOfBirth
            };
            _userRepository.Update(updatedUser);

            var foundUser = _userRepository.FindByParameter(_user.EmailAddress);
            Assert.IsNotNull(foundUser, "The updated user was not found in the repository.");
            Assert.AreEqual("John Updated", foundUser.Name, "User name was not updated correctly.");
            Assert.AreEqual(_user.LastName, foundUser.LastName, "User last name changed unexpectedly.");
            Assert.AreEqual(_user.EmailAddress, foundUser.EmailAddress, "User email changed unexpectedly.");
            Assert.AreEqual(_user.Password, foundUser.Password, "User password changed unexpectedly.");
            Assert.AreEqual(_user.Rol, foundUser.Rol, "User role changed unexpectedly.");
            Assert.AreEqual(_user.DateOfBirth, foundUser.DateOfBirth, "User date of birth changed unexpectedly.");
        }

        [TestMethod]
        public void Clear_Should_Remove_All_Users()
        {
            _userRepository.Clear();
            var users = _userRepository.GetList();
            Assert.AreEqual(0, users.Count, "The repository still contains users after calling Clear.");
        }

        [TestMethod]
        public void GetAll_Should_Return_All_Users()
        {
            _userRepository.Add(_user);
            _userRepository.Add(_user2);
            var result = _userRepository.GetList();
            Assert.IsNotNull(result, "Result should not be null.");
            Assert.AreEqual(2, result.Count, "Number of users does not match.");
            Assert.IsTrue(result.Any(u => u.EmailAddress == _user.EmailAddress), "User 1 is not in the list.");
            Assert.IsTrue(result.Any(u => u.EmailAddress == _user2.EmailAddress), "User 2 is not in the list.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_Exception_With_Empty_Email()
        {
            _userRepository.FindByParameter("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_Exception_With_Null_Email()
        {
            _userRepository.FindByParameter(null);
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Null_If_User_Not_Found()
        {
            var result = _userRepository.FindByParameter("nonexistent@example.com");
            Assert.IsNull(result, "Result should be null when no user is found.");
        }

        [TestMethod]
        public void Exists_Should_Return_True_With_Valid_Key()
        {
            _userRepository.Add(_user);
            var result = _userRepository.Exists(_user.EmailAddress);
            Assert.IsTrue(result, "Exists method should return true for an existing email.");
        }

        [TestMethod]
        public void Exists_Should_Return_False_With_Nonexistent_Key()
        {
            var result = _userRepository.Exists("nonexistent@example.com");
            Assert.IsFalse(result, "Exists method should return false for a nonexistent email.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Exists_Should_Throw_Exception_With_Empty_Key()
        {
            _userRepository.Exists("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Exists_Should_Throw_Exception_With_Null_Key()
        {
            _userRepository.Exists(null);
        }
        
        [TestMethod]
        public void Exists_Should_Return_False_With_Invalid_Email_Format()
        {
            var result = _userRepository.Exists("invalid-email-format");
            Assert.IsFalse(result, "Exists should return false for an invalid email format.");
        }

        [TestMethod]
        public void Exists_Should_Handle_Case_Insensitive_Emails()
        {
            _userRepository.Add(_user);
            var result = _userRepository.Exists("JOHN.DOE@EXAMPLE.COM");
            Assert.IsTrue(result, "Exists should return true regardless of email case sensitivity.");
        }
        [TestMethod]
        public void FindByParameter_Should_Return_Null_When_Repository_Is_Empty()
        {
            var result = _userRepository.FindByParameter("nonexistent@example.com");
            Assert.IsNull(result, "Result should be null when no users are present.");
        }
        
    }
}
