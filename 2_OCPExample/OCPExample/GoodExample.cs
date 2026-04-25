using System;
using System.Collections.Generic;
using System.Text;

namespace OCPExample
{
    public class GoodExample
    {
        public interface INotificationService
        {
            string ChannelName { get; }
            void Send(string message);
        }

        public class EmailNotificationService : INotificationService
        {
            public string ChannelName => "Email";
            public void Send(string message)
            {
                Console.WriteLine("Sending Email: " + message);
            }
        }
        public class SmsNotificationService : INotificationService
        {
            public string ChannelName => "SMS";
            public void Send(string message)
            {
                Console.WriteLine("Sending SMS: " + message);
            }
        }
        public class PushNotificationService : INotificationService
        {
            public string ChannelName => "Push";
            public void Send(string message)
            {
                Console.WriteLine("Sending Push: " + message);
            }
        }

        public static class GoodDemo
        {
            public static void Run()
            {
                List<INotificationService> notificationServices = new List<INotificationService>
                {
                    new EmailNotificationService(),
                    new SmsNotificationService(),
                    new PushNotificationService()
                };

                foreach (var service in notificationServices)
                {
                    service.Send("Hello via " + service.ChannelName + "!");
                }
            }
        }
    }
}
