using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository.Test
{
    [TestClass]
    public class CommentRepositoryMemoryTests
    {
        private CommentRepositoryMemory _commentRepository;
        private SqlContext _context;
        private User _admin;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new SqlContext(options);
            _commentRepository = new CommentRepositoryMemory(_context);
            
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
        public void Add_Comment_Should_Add_Comment_To_Repository()
        {
            var comment = new Comment { CommentTitle = "Comment A" };

            var result = _commentRepository.Add(comment);
            var commentsInRepo = _context.Comments.ToList();

            Assert.IsNotNull(result);
            Assert.IsTrue(commentsInRepo.Contains(comment), "El comentario no fue agregado al repositorio.");
            Assert.AreEqual(comment.CommentTitle, result.CommentTitle);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Add_Comment_Should_Throw_ArgumentNullException_When_Comment_Is_Null()
        {
            _commentRepository.Add(null);
        }

        [TestMethod]
        public void Remove_Comment_Should_Remove_Comment_From_Repository()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            _commentRepository.Add(comment);
            _commentRepository.Remove(comment);
            Assert.IsFalse(_commentRepository.GetList().Contains(comment));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Remove_Comment_Should_Throw_ArgumentNullException_When_Comment_Is_Null()
        {
            _commentRepository.Remove(null);
        }

        [TestMethod]
        public void FindByParameter_Should_Return_Correct_Comment_By_Title()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            _commentRepository.Add(comment);
            var result = _commentRepository.FindByParameter("Comment A");
            Assert.AreEqual(comment, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_Title_Is_Empty()
        {
            _commentRepository.FindByParameter("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindByParameter_Should_Throw_ArgumentException_When_Title_Is_Null()
        {
            _commentRepository.FindByParameter(null);
        }
        [TestMethod]
        public void GetList_Should_Return_All_Comments()
        {
            
            var team = new Team { TeamName = "Team A" };
            _context.Teams.Add(team);
            _context.SaveChanges();

            var panel = new Panel
            {
                PanelName = "Panel A",
                PanelDescription = "Description A",
                Team = team
            };
            _context.Panels.Add(panel);
            _context.SaveChanges();

            var task = new PanelTask
            {
                TaskTitle = "Task A",
                TaskDescription = "Description A",
                Panel = panel
            };
            
            var comment1 = new Comment { CommentTitle = "Comment A", CommentBody = "null", CommentDate = DateTime.Today, CommentResolved = false, CommentResolvedBy = null, CommentResolvedDate = null, CreatorUser = _admin, PanelTaskId = 15 , Task = task };
            var comment2 = new Comment { CommentTitle = "Comment B" , CommentBody = "null", CommentDate = DateTime.Today, CommentResolved = false, CommentResolvedBy = null, CommentResolvedDate = null, CreatorUser = _admin, PanelTaskId = 15, Task = task};
            _commentRepository.Add(comment1);
            _commentRepository.Add(comment2);

            var result = _commentRepository.GetList();

            Assert.AreEqual(2, result.Count, "El número de comentarios devueltos es incorrecto.");
            Assert.IsTrue(result.Any(c => c.CommentTitle == "Comment A"));
            Assert.IsTrue(result.Any(c => c.CommentTitle == "Comment B"));
        }

        [TestMethod]
        public void Exists_Should_Return_True_If_Comment_Exists()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            _commentRepository.Add(comment);
            
            var exists = _commentRepository.Exists("Comment A");
            
            Assert.IsTrue(exists, "El método Exists debería devolver true para comentarios existentes.");
        }

        [TestMethod]
        public void Exists_Should_Return_False_If_Comment_Does_Not_Exist()
        {
            var exists = _commentRepository.Exists("Nonexistent Comment");

            Assert.IsFalse(exists, "El método Exists debería devolver false para comentarios no existentes.");
        }

        /*[TestMethod]
        public void Update_Comment_Should_Update_Existing_Comment()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            _commentRepository.Add(comment);
            var updatedComment = new Comment { CommentTitle = "Comment A", CommentBody = "Updated Comment A" };
            _commentRepository.Update(updatedComment);
            var result = _commentRepository.FindByParameter("Comment A");
            Assert.AreEqual("Updated Comment A", result.CommentBody);
        }*/
    }
}


