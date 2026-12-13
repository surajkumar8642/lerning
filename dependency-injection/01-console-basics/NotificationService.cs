namespace ConsoleBasics;

public interface IMessageSender
{
    void Send(string message);
}

public sealed class ConsoleMessageSender : IMessageSender
{
    public void Send(string message) => Console.WriteLine($"Message: {message}");
}

public sealed class NotificationService
{
    private readonly IMessageSender _messageSender;

    public NotificationService(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Notify(string message)
    {
        _messageSender.Send(message);
    }
}
