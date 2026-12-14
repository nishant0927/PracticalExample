using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Example
{
    public class NotificationService
    {
        public static void SendEmail()
        {
            Console.WriteLine("Sending Email");
        }
        public static void SendSms()
        {
            Console.WriteLine("Sending SMS");
        }
        public static void SendPushNotification()
        {
            Console.WriteLine("Sending Push Notification");
        }
    }
}
