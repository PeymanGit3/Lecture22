using Lecture22;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UserAuthApp
{
    internal class Program
    {
        static List<User> users = new List<User>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Verify");
                Console.WriteLine("3. Login");
                Console.WriteLine("4. Exit");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register();
                        break;
                    case "2":
                        Verify();
                        break;
                    case "3":
                        Login();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void Register()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            // Email zaten kayıtlı mı kontrol et
            if (users.Any(u => u.Email == email))
            {
                Console.WriteLine("This email is already registered.");
                return;
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            string verificationCode = GenerateVerificationCode();

            User newUser = new User
            {
                Id = nextId++,
                Username = username,
                Email = email,
                Password = password,
                IsVerified = false,
                VerificationCode = verificationCode
            };

            users.Add(newUser);

            Console.WriteLine("Registration successful!");
            Console.WriteLine($"Your verification code is: {verificationCode}");
            Console.WriteLine("(In a real app this would be sent via email)");
        }

        static void Verify()
        {
            Console.Write("Enter your email: ");
            string email = Console.ReadLine();

            User user = users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                Console.WriteLine("No user found with this email.");
                return;
            }

            if (user.IsVerified)
            {
                Console.WriteLine("This account is already verified.");
                return;
            }

            Console.Write("Enter verification code: ");
            string code = Console.ReadLine();

            if (code == user.VerificationCode)
            {
                user.IsVerified = true;
                Console.WriteLine("Account verified successfully!");
            }
            else
            {
                Console.WriteLine("Invalid verification code.");
            }
        }

        static void Login()
        {
            Console.Write("Enter email: ");
            string email = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            User user = users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                Console.WriteLine("No user found with this email.");
                return;
            }

            if (!user.IsVerified)
            {
                Console.WriteLine("Account is not verified yet. Please verify first.");
                return;
            }

            if (user.Password != password)
            {
                Console.WriteLine("Incorrect password.");
                return;
            }

            Console.WriteLine($"Login successful! Welcome, {user.Username}.");
        }

        static string GenerateVerificationCode()
        {
            Random rand = new Random();
            return rand.Next(1000, 9999).ToString();
        }
    }
}