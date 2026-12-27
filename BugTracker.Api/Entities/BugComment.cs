namespace BugTracker.Api.Entities;

public class BugComment : BaseEntity
{
    public int BugId { get; set; }
    public Bug? Bug { get; set; }

    public int AuthorId { get; set; }
    public User? Author { get; set; }

    public string Type { get; set; } = CommentType.Comment;
    public string Text { get; set; } = string.Empty;
}
