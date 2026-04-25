using System;

namespace SRPExample
{
    public class UserServiceBad
    {
        public void RegisterUser(string username)
        {
            Console.WriteLine($"User {username} registered successfully.");
            Console.WriteLine($"User {username} saved to database.");
            Console.WriteLine($"Welcome email sent to {username}.");
            Console.WriteLine($"Registration logged for {username}.");
        }
    }

    public static class BadDemo
    {
        public static void Run()
        {
            var userService = new UserServiceBad();
            userService.RegisterUser("Hazem Aldriny");
        }
    }
}