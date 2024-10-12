
using Domain;
using Repository;

namespace RepositoryTests
{
    [TestClass]
    public class CommentRepositoryMemoryTests
    {
        private CommentRepositoryMemory _commentRepository;

        [TestInitialize]
        public void Setup()
        {
            _commentRepository = new CommentRepositoryMemory();
        }

        [TestMethod]
        public void Add_Comment_Should_Add_Comment_To_Repository()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            var result = _commentRepository.Add(comment);
            Assert.IsTrue(_commentRepository.GetList().Contains(comment));
            Assert.AreEqual(comment, result);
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
            var comment1 = new Comment { CommentTitle = "Comment A" };
            var comment2 = new Comment { CommentTitle = "Comment B" };
            _commentRepository.Add(comment1);
            _commentRepository.Add(comment2);
            var result = _commentRepository.GetList();
            Assert.IsTrue(result.Contains(comment1));
            Assert.IsTrue(result.Contains(comment2));
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Exists_Should_Throw_NotImplementedException()
        {
            _commentRepository.Exists("Comment A");
        }

        [TestMethod]
        public void Update_Comment_Should_Update_Existing_Comment()
        {
            var comment = new Comment { CommentTitle = "Comment A" };
            _commentRepository.Add(comment);
            var updatedComment = new Comment { CommentTitle = "Comment A", CommentBody = "Updated Comment A" };
            _commentRepository.Update(updatedComment);
            var result = _commentRepository.FindByParameter("Comment A");
            Assert.AreEqual("Updated Comment A", result.CommentBody);
        }
    }
}
