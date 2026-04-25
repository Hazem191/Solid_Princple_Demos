using System;
using System.Collections.Generic;
using System.Text;

namespace OCPExample
{
    public class BadExample
    {
        public class NotificationService
        {
            public void SendEmail(string type, string message)
            {
                if (type == "Email")
                {
                    Console.WriteLine("Sending Email: " + message);

                }
                else if (type == "SMS")
                {
                    Console.WriteLine("Sending SMS: " + message);
                }
                else if (type == "Push")
                {
                    Console.WriteLine("Sending Push: " + message);
                }
            }
        }

        public static class BadDemo
        {
            public static void Run()
            {
                var notificationService = new NotificationService();
                notificationService.SendEmail("Email", "Hello via Email!");
                notificationService.SendEmail("SMS", "Hello via SMS!");
                notificationService.SendEmail("Push", "Hello via Push!");
            }
        }
    }
}
 