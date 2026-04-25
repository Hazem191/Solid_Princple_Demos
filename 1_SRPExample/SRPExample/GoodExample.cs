using System;

namespace SRPExample
{
    public class UserRepository
    {
        public void SaveUser(string username)
        {
            Console.WriteLine($"User {username} saved to database.");
        }
    }

    public class EmailService
    {
        public void SendWelcomeEmail(string username)
        {
            Console.WriteLine($"Welcome email sent to {username}.");
        }
    }

    public class LoggingService
    {
        public void LogRegistration(string username)
        {
            Console.WriteLine($"Registration logged for {username}.");
        }
    }

    public class UserServiceGood
    {
        private readonly UserRepository _userRepository;
        private readonly EmailService _emailService;
        private readonly LoggingService _loggingService;

        public UserServiceGood(
            UserRepository userRepository,
            EmailService emailService,
            LoggingService loggingService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _loggingService = loggingService;
        }

        public void RegisterUser(string username)
        {
            Console.WriteLine($"User {username} registered successfully.");

            _userRepository.SaveUser(username);
            _emailService.SendWelcomeEmail(username);
            _loggingService.LogRegistration(username);
        }
    }

    public static class GoodDemo
    {
        public static void Run()
        {
            var userRepository = new UserRepository();
            var emailService = new EmailService();
            var loggingService = new LoggingService();

            var userService = new UserServiceGood(
                userRepository,
                emailService,
                loggingService);

            userService.RegisterUser("Hazem Aldriny");
        }
    }
}