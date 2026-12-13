using ConsoleBasics;

// Composition root: choose the implementation in one place.
IMessageSender sender = new ConsoleMessageSender();
var notificationService = new NotificationService(sender);

notificationService.Notify("Dependency Injection is working!");
