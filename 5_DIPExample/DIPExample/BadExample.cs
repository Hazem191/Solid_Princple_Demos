using System;
using System.Collections.Generic;
using System.Text;
using static DIPExample.BadExample;
using static DIPExample.GoodExample;

namespace DIPExample
{
    public class BadExample
    {
        public class EmailSender
        {
            public void SendEmail(string message)
            {
                Console.WriteLine($"Sending Email: {message}");
            }
        }

        public class OrderService
        {
            private readonly EmailSender _emailSender;
            public OrderService()
            {
                _emailSender = new EmailSender(); // using concrete class directly (new)
            }
            public void PlaceOrder()
            {
                Console.WriteLine("Order placed successfully.");
                _emailSender.SendEmail("Order placed successfully!"); // directly using EmailSender
            }
        }

        public static class BadDemo
        {
            public static void Run()
            {
                OrderService orderService = new OrderService();
                orderService.PlaceOrder();
            }
        }
    }
}
