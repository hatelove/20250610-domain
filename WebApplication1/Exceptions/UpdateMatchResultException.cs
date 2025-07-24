using WebApplication1.Enums;

namespace WebApplication1.Exceptions;

public class UpdateMatchResultException: Exception
{
    public UpdateMatchResultException()
    {
    }

    public UpdateMatchResultException(string? message) : base(message)
    {
    }

    public UpdateMatchResultException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    public MatchEvent MatchEvent { get; set; }
    public string OriginalMatchResult { get; set; }
}