using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Net;
using System.Reflection;
using System.Transactions;

class Video
{
    
    private List<Comment> comments = new List<Comment>();
    private string _title;
    private string _author;
    private int _length;
    
    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;

    }

    public void AddComment(Comment comment)
    {
        comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return comments.Count;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetAuthor()
    {
        return _author;
    }

    public int GetLengthInSeconds()
    {
        return _length;
    }

    public List<Comment> GetComments()
    {
        return comments;
    }

}
