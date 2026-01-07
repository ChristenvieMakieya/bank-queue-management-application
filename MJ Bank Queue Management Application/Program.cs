using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace MJ_Bank_Queue_Management_Application
{
    internal class Program
    {
        static Queue<Customer> customerQueue = new Queue<Customer>();
        static DatabaseHandler dbHandler = new DatabaseHandler();

        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("\n***MJ BANK QUEUE MANAGEMENT APPLICATION***");
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. Add customer to the queue.");
                Console.WriteLine("2. Serve next customer.");
                Console.WriteLine("3. Peek at next customer.");
                Console.WriteLine("4. View total customers in queue.");
                Console.WriteLine("5. View all served customers.");
                Console.WriteLine("6. Exit.");
                Console.Write("Your choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddCustomer();
                        break;
                    case "2":
                        ServeCustomer();
                        break;
                    case "3":
                        PeekCustomer();
                        break;
                    case "4":
                        ViewQueueCount();
                        break;
                    case "5":
                        dbHandler.DisplayServedCustomers();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid input. Try again.");
                        break;
                }
            }
        }

        static void AddCustomer()
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Service Type (Deposit/Withdrawal): ");
            string serviceType = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(serviceType))
            {
                Console.WriteLine("Invalid input. Name and service type are required.");
                return;
            }

            customerQueue.Enqueue(new Customer(name, serviceType));
            Console.WriteLine("Customer added to queue.");
        }

        static void ServeCustomer()
        {
            if (customerQueue.Count == 0)
            {
                Console.WriteLine("Queue is empty.");
                return;
            }

            Customer served = customerQueue.Dequeue();
            dbHandler.InsertServedCustomer(served);
            Console.WriteLine($"Served: {served.Name} - {served.ServiceType}");
        }

        static void PeekCustomer()
        {
            if (customerQueue.Count == 0)
            {
                Console.WriteLine("Queue is empty.");
                return;
            }

            Customer next = customerQueue.Peek();
            Console.WriteLine($"Next: {next.Name} - {next.ServiceType}");
        }

        static void ViewQueueCount()
        {
            Console.WriteLine($"Customers in queue: {customerQueue.Count}");
        }
    }

    public class Customer
    {
        public string Name { get; set; }
        public string ServiceType { get; set; }

        public Customer(string name, string serviceType)
        {
            Name = name;
            ServiceType = serviceType;
        }
    }
}

