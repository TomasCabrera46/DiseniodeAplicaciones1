using Microsoft.EntityFrameworkCore;
using Domain;

namespace Repository.Test
{
    [TestClass]
    public class NotificationRepositoryMemoryTests
    {
        private NotificationRepositoryMemory _notificationRepository;
        private SqlContext _context;
        private User _user;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            _notificationRepository = new NotificationRepositoryMemory(_context);
            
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
    }
}