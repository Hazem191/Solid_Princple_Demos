using System;
using System.Collections.Generic;
using System.Text;

namespace DIPExample
{
    public class GoodExample
    {
        public interface INotificationService
        {
            void SendNotification(string message);
        }
        public class EmailSender : INotificationService
        {
            public void SendNotification(string message)
            {
                Console.WriteLine($"Sending Email: {message}");
            }
        }

        public class SMSSender : INotificationService
        {
            public void SendNotification(string message)
            {
                Console.WriteLine($"Sending SMS: {message}");
            }
        }
        public class OrderService
        {
            private readonly INotificationService _notificationService;
            public OrderService(INotificationService notificationService)
            {
                _notificationService = notificationService; // using abstraction (interface) instead of concrete class
            }
            public void PlaceOrder()
            {
                Console.WriteLine("Order placed successfully.");
                _notificationService.SendNotification("Order placed successfully!"); // using interface to send notification
            }

        }
        public static class GoodDemo
        {
            public static void Run()
            {
                INotificationService emailSender = new EmailSender(); // using interface to create instance
                INotificationService smsSender = new SMSSender(); // using interface to create instance
                OrderService orderService = new OrderService(emailSender); // injecting dependency through constructor
                OrderService orderService2 = new OrderService(smsSender); // Creating another OrderService with a different notification service didn't require any changes to the OrderService class, demonstrating the flexibility provided by the Dependency Inversion Principle.
                orderService.PlaceOrder();
                orderService2.PlaceOrder();
            }
        }
    }
}
