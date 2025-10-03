using System;

namespace PrinciplesDemoLab
{
    // ===================== DRY =====================
    public class Logger
    {
        public void Log(string level, string message)
        {
            Console.WriteLine($"{level.ToUpper()}: {message}");
        }

        public void LogError(string message) => Log("ERROR", message);
        public void LogWarning(string message) => Log("WARNING", message);
        public void LogInfo(string message) => Log("INFO", message);
    }

    public class DatabaseConfig
    {
        public static string ConnectionString = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
    }

    public class DatabaseService
    {
        public void Connect()
        {
            string connectionString = DatabaseConfig.ConnectionString;
            Console.WriteLine($"Connecting to DB with: {connectionString}");
        }
    }

    public class LoggingService
    {
        public void Log(string message)
        {
            string connectionString = DatabaseConfig.ConnectionString;
            Console.WriteLine($"Logging to DB ({connectionString}): {message}");
        }
    }

    // ===================== KISS =====================
    public class NumberProcessor
    {
        public void PrintPositiveNumbers(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0) return;

            foreach (var number in numbers)
            {
                if (number > 0)
                {
                    Console.WriteLine(number);
                }
            }
        }

        public int Divide(int a, int b)
        {
            if (b == 0) return 0;
            return a / b;
        }
    }

    // ===================== YAGNI =====================
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public void SaveToDatabase()
        {
            Console.WriteLine($"Saving user {Name} to database.");
        }
    }

    public class FileReader
    {
        public string ReadFile(string filePath)
        {
            Console.WriteLine($"Reading file: {filePath}");
            return "file content";
        }
    }

    public class ReportGenerator
    {
        public void GeneratePdfReport()
        {
            Console.WriteLine("Generating PDF report...");
        }
    }

    // ===================== Main =====================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DRY ===");
            var logger = new Logger();
            logger.LogError("Something went wrong");
            logger.LogWarning("This is a warning");
            logger.LogInfo("Info message");

            var dbService = new DatabaseService();
            dbService.Connect();
            var logService = new LoggingService();
            logService.Log("User login");

            Console.WriteLine("\n=== KISS ===");
            var processor = new NumberProcessor();
            processor.PrintPositiveNumbers(new int[] { 3, -1, 0, 7 });
            Console.WriteLine($"10 / 2 = {processor.Divide(10, 2)}");
            Console.WriteLine($"10 / 0 = {processor.Divide(10, 0)}");

            Console.WriteLine("\n=== YAGNI ===");
            var user = new User { Name = "Alice", Email = "alice@example.com" };
            user.SaveToDatabase();

            var reader = new FileReader();
            reader.ReadFile("test.txt");

            var report = new ReportGenerator();
            report.GeneratePdfReport();
        }
    }
}

