namespace FluentBot.Handlers.Configuration;

public class HandlersConfigurationBuilder
{
    private char colonChar = ':';

    public HandlersConfiguration Build()
    {
        return new HandlersConfiguration()
        {
            ColonChar = colonChar
        };
    }

    public HandlersConfigurationBuilder UseColon(char colonChar) 
    {
        this.colonChar = colonChar;
        return this;
    }
}
