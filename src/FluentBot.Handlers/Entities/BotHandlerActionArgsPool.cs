namespace FluentBot.Handlers.Entities;

internal class BotHandlerActionArgsPool
{
    private readonly ArgsPool<int> intPool;
    private readonly ArgsPool<string?> stringPool;

    public BotHandlerActionArgsPool(string[] args)
    {
        List<int> intArgs = [];
        List<string?> stringArgs = [];

        foreach (var arg in args)
        {
            if (int.TryParse(arg, out int intArg))
                intArgs.Add(intArg);
            else if (!string.IsNullOrEmpty(arg) && !string.IsNullOrWhiteSpace(arg))
                stringArgs.Add(arg);
        }

        intPool = new(intArgs);
        stringPool = new(stringArgs);
    }

    public int TakeInt()
    {
        return intPool.Take();
    }

    public string? TakeString()
    {
        return stringPool.Take();
    }
}

internal class ArgsPool<T>(IList<T?> args)
{
    private IList<T?> args = args;
    private int currentArg = 0;

    public T? Take()
    {
        if (args.Count <= currentArg) return default;
        return args[currentArg++];
    }
}