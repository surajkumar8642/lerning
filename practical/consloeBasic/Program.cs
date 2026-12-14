
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);


/*
using System.Net.Http.Headers;

public class Program()
{
    INotificationService ins = new notificationService();

    public static void Main(string[] args){

        notificationService ns = new notificationService();
        ns.Notify("hello");
        INotificationService ins = new notificationService();
        ins.Notify("hello interface");
       Console.WriteLine(ins.NotificationStatus(5).ToString());

        Console.WriteLine(ins.NotificationStatus(4).ToString());
        Console.WriteLine(ins.NotificationStatus(8).ToString());




    }

}
*/

public interface INotificationService
{
    public void Notify(string message);
    public bool NotificationStatus(int notificationID);
}






public sealed class notificationService:INotificationService
{
    private  consoleMessageSender _sender => new();

    public void Notify(string message) => _sender.Gsend(message);

   public bool NotificationStatus (int notificationID)
    {
       return _sender.getStatus(notificationID);
    }

   
}

public sealed class consoleMessageSender
{

    public void Gsend(string msg) => Console.WriteLine("text we pass : " + msg);

    public bool getStatus(int id)
    {
        return id % 2 == 0 ? true : false;
    }
    //goole notification service 

}



var app = builder.Build();

app.MapGet("/", (INotificationService notificationService) => Results.Ok("hello"));

   

app.Run();






    









