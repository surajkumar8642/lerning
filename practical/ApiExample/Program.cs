var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<INotificationService, notificationService>();
var app = builder.Build();



app.MapGet("/", (INotificationService ins) => Results.Ok(ins.Notify()));

app.Run();


public interface INotificationService

{
    public notificationRecord Notify();

}






public sealed class notificationService : INotificationService
{
    private consoleMessageSender _sender => new();

    public notificationRecord Notify() => _sender.Gsend();

   


}

public sealed class consoleMessageSender
{

    public notificationRecord Gsend() {
        return new notificationRecord("hello",2);
    }

   
    //goole notification service 

}

public record notificationRecord(string message, int notificationId);


