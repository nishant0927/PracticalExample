
using Delegates_Example;

public delegate void NotificationDelegate();
public class Program
{
    static void Main()
    {

        NotificationDelegate notificationDelegate1 =new NotificationDelegate(NotificationService.SendEmail);
        NotificationDelegate notificationDelegate = NotificationService.SendEmail;
        notificationDelegate += NotificationService.SendSms;
        notificationDelegate += NotificationService.SendPushNotification;
        notificationDelegate.Invoke();
    }
}
