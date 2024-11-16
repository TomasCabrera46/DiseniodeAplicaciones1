/*
using Domain;

namespace Repository.Test
{
    [TestClass]
    public class UserRepositoryMemoryTests
    {
        private UserRepositoryMemory _userRepository;

        [TestInitialize]
        public void Setup()
        {
            _userRepository = new UserRepositoryMemory();
        }

        [TestMethod]
        public void Add_User_Should_Add_User_To_Repository()
        {
            var user = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            var result = _userRepository.Add(user);
            Assert.IsTrue(_userRepository.GetList().Contains(user));
            Assert.AreEqual(user, result);
        }

        [TestMethod]
        public void Remove_User_Should_Remove_User_From_Repository()
        {
            var user = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            _userRepository.Add(user);
            _userRepository.Remove(user);
            Assert.IsFalse(_userRepository.GetList().Contains(user));
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Correct_User_By_Email()
        {
            var user = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            _userRepository.Add(user);
            var result = _userRepository.FindByParameter("john.doe@example.com");
            Assert.AreEqual(user, result);
        }

        [TestMethod]
        public void Update_User_Should_Update_Existing_User()
        {
            var user = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            _userRepository.Add(user);
            var updatedUser = new User { Name = "John Updated", EmailAddress = "john.doe@example.com" };
            _userRepository.Update(updatedUser);
            var foundUser = _userRepository.FindByParameter("john.doe@example.com");
            Assert.AreEqual("John Updated", foundUser.Name);
        }

        [TestMethod]
        public void Clear_Should_Remove_All_Users()
        {
            var user1 = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            var user2 = new User { Name = "Jane", EmailAddress = "jane.doe@example.com" };
            _userRepository.Add(user1);
            _userRepository.Add(user2);
            _userRepository.Clear();
            Assert.AreEqual(0, _userRepository.GetList().Count);
        }

        [TestMethod]
        public void GetAll_Should_Return_All_Users()
        {
            var user1 = new User { Name = "John", EmailAddress = "john.doe@example.com" };
            var user2 = new User { Name = "Jane", EmailAddress = "jane.doe@example.com" };
            _userRepository.Add(user1);
            _userRepository.Add(user2);
            var result = _userRepository.GetAll();
            Assert.IsTrue(result.Contains(user1));
            Assert.IsTrue(result.Contains(user2));
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void FindByName_Should_Throw_NotImplementedException()
        {
            _userRepository.FindByName("123");
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException()
        {
            _userRepository.Exists("test@example.com");
        }
        
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void FindByName_Should_Throw_NotImplementedException_With_Valid_Id()
        {
            _userRepository.FindByName("valid-id");
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void FindByName_Should_Throw_NotImplementedException_With_Empty_Id()
        {
            _userRepository.FindByName("");
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void FindByName_Should_Throw_NotImplementedException_With_Null_Id()
        {
            _userRepository.FindByName(null);
        }
        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException_With_Valid_Key()
        {
            _userRepository.Exists("valid-key");
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException_With_Empty_Key()
        {
            _userRepository.Exists("");
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException_With_Null_Key()
        {
            _userRepository.Exists(null);
        }

    }
}
*/
