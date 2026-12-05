namespace FluentBot.Core.Exceptions;

public class RequestException : Exception
{
	public RequestException(string? description = null, Exception? innerException = null) : base(description, innerException)
	{
		Description = description;
	}

	public RequestException()
	{

	}

    public string? Description { get; set; }
}
