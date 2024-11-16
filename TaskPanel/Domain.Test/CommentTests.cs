/*namespace Domain.Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using ExceptionsDomain;

[TestClass]

public class CommentTests
{
    [TestMethod]

    public void CreateComment()
    {
        Comment comment = new Comment();

        Assert.IsNotNull(comment);
    }

    [TestMethod]
    public void CreateCommentWithTitle()
    {
        Comment comment = new Comment();
        string titleExpected = "Comment Title";
        comment.CommentTitle = titleExpected;
        Assert.AreEqual(titleExpected, comment.CommentTitle);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithNullTitle()
    {
        Comment comment = new Comment();
        string? titleExpected = null;
        comment.CommentTitle = titleExpected;
        Assert.AreEqual(titleExpected, comment.CommentTitle);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithEmptyTitle()
    {
        Comment comment = new Comment();
        string titleExpected = "";
        comment.CommentTitle = titleExpected;
        Assert.AreEqual(titleExpected, comment.CommentTitle);
    }

    [TestMethod]
    public void CreateCommentWithBody()
    {
        Comment comment = new Comment();
        string bodyExpected = "Comment body";
        comment.CommentBody = bodyExpected;
        Assert.AreEqual(bodyExpected, comment.CommentBody);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithNullBody()
    {
        Comment comment = new Comment();
        string? bodyExpected = null;
        comment.CommentTitle = bodyExpected;
        Assert.AreEqual(bodyExpected, comment.CommentBody);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithEmptyBody()
    {
        Comment comment = new Comment();
        string bodyExpected = "";
        comment.CommentBody = bodyExpected;
        Assert.AreEqual(bodyExpected, comment.CommentBody);
    }

    [TestMethod]
    public void CreateCommentWithDate()
    {
        Comment comment = new Comment();
        DateTime commentDate = DateTime.Now;
        comment.CommentDate = commentDate;
        Assert.AreEqual(commentDate, comment.CommentDate);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithDateInThePast()
    {
        Comment comment = new Comment();
        DateTime commentDate = new DateTime(2020, 1, 1);
        comment.CommentDate = commentDate;
        Assert.AreEqual(commentDate, comment.CommentDate);
    }
    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentWithDateInTheFuture()
    {
        Comment comment = new Comment();
        DateTime commentDate = new DateTime(2028, 1, 1);
        comment.CommentDate = commentDate;
        Assert.AreEqual(commentDate, comment.CommentDate);
    }
    [TestMethod]
    public void CreateCommentWithResolved()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;

        Assert.IsTrue(comment.CommentResolved);
    }

    [TestMethod]
    public void CreateCommentWithNotResolved()
    {
        Comment comment = new Comment();
        comment.CommentResolved = false;

        Assert.IsFalse(comment.CommentResolved);
    }

    [TestMethod]
    public void CommentResolvedWithResolvedByAndDate()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;
        User user = new User{Name = "Tomas Perez", LastName = "Cabrera Perez"};
        DateTime resolvedDateExpected = DateTime.Now;

        comment.CommentResolvedBy = user;
        comment.CommentResolvedDate = resolvedDateExpected;

        Assert.AreEqual(user, comment.CommentResolvedBy);
        Assert.AreEqual(resolvedDateExpected, comment.CommentResolvedDate);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void SetCommentResolvedByWhenNotResolved()
    {
        Comment comment = new Comment();
        comment.CommentResolved = false;
        User user = new User{Name = "Tomas Perez", LastName = "Cabrera Perez"};

        comment.CommentResolvedBy = user;
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void SetCommentResolvedDateWhenNotResolved()
    {
        Comment comment = new Comment();
        comment.CommentResolved = false;

        comment.CommentResolvedDate = DateTime.Now;
    }

    [TestMethod]
    public void ClearResolvedByAndResolvedDateWhenNotResolved()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;

        comment.CommentResolvedDate = DateTime.Now;

        comment.CommentResolved = false;

        Assert.IsNull(comment.CommentResolvedBy);
        Assert.IsNull(comment.CommentResolvedDate);
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentResolvedByWithNull()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;
        comment.CommentResolvedBy = null;
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentResolvedByWithEmpty()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;
        comment.CommentResolvedBy = null;
    }

    [TestMethod]
    [ExpectedException(typeof(CommentException))]
    public void CreateCommentResolvedDateBeforeCommentDate()
    {
        Comment comment = new Comment();
        comment.CommentResolved = true;
        comment.CommentDate = DateTime.Now;
        
        comment.CommentResolvedDate = comment.CommentDate.AddDays(-1);
    }
    

}*/