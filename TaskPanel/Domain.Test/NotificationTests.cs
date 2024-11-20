using Domain;
using Domain.ExceptionsDomain;

namespace Domain.Tests
{
    [TestClass]
    public class NotificationTest
    {
        [TestMethod]
        public void CreateNotificationWithoutParameters_ShouldCreateEmptyNotification()
        {
            Notification notification = new Notification();
            
            Assert.IsNotNull(notification);
            Assert.IsNull(notification.Message);
            Assert.AreEqual(0, notification.Id);
            Assert.AreEqual(0, notification.UserId);
            Assert.IsNull(notification.User);
        }

        [TestMethod]
        public void CreateNotificationWithMessage_ShouldAssignMessage()
        {
            string message = "This is a test notification";
            
            Notification notification = new Notification(message);

            Assert.IsNotNull(notification);
            Assert.AreEqual(message, notification.Message);
        }

        [TestMethod]
        public void SetNotificationProperties_ShouldAssignAllValuesCorrectly()
        {
            Notification notification = new Notification();
            string message = "Test notification message";
            int userId = 123;

            notification.Message = message;
            notification.UserId = userId;
            notification.Id = 1;

            Assert.AreEqual(1, notification.Id);
            Assert.AreEqual(userId, notification.UserId);
            Assert.AreEqual(message, notification.Message);
        }

        [TestMethod]
        public void CreateNotificationWithEmptyMessage_ShouldAllowEmptyMessage()
        {
            string emptyMessage = "";

            Notification notification = new Notification(emptyMessage);

            Assert.IsNotNull(notification);
            Assert.AreEqual(emptyMessage, notification.Message);
        }

        [TestMethod]
        public void CreateNotificationWithNullMessage_ShouldAllowNullMessage()
        {
            Notification notification = new Notification(null);

            Assert.IsNotNull(notification);
            Assert.IsNull(notification.Message);
        }
    }
}
