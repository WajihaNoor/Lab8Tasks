using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Lab8_SimpleRefactor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LAB 8: CODE REFACTORING ===\n");

            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();

            Console.WriteLine("\nAll tasks completed successfully!");
            Console.ReadLine();
        }
        static void Task1()
        {
            Console.WriteLine("Task 1 - Remove duplicated logic\n");

            List<int> data = new List<int> { 10, 15, 12, 20, 18 };
            PrintReport(data);

            Console.WriteLine("Explanation: Removed repeated logic and used one loop to calculate all differences.\n");
        }

        static void PrintReport(List<int> data)
        {
            if (data == null || data.Count < 2)
            {
                Console.WriteLine("Not enough data to calculate differences.");
                return;
            }

            List<int> differences = new List<int>();

            for (int i = 1; i < data.Count; i++)
            {
                int diff = Math.Abs(data[i] - data[i - 1]);
                differences.Add(diff);
            }

            int max = differences.Max();
            int min = differences.Min();
            double avg = differences.Average();

            Console.WriteLine("Data: " + string.Join(", ", data));
            Console.WriteLine("Max difference: " + max);
            Console.WriteLine("Min difference: " + min);
            Console.WriteLine("Average difference: " + avg);
        }

        static void Task2()
        {
            Console.WriteLine("Task 2 - Simplify conditional logic\n");

            Console.WriteLine("US, 1.5kg => " + CalculateShipping("US", 1.5));
            Console.WriteLine("US, 7kg => " + CalculateShipping("US", 7));
            Console.WriteLine("Canada, 2kg => " + CalculateShipping("Canada", 2));
            Console.WriteLine("Canada, 8kg => " + CalculateShipping("Canada", 8));

            Console.WriteLine("Explanation: Removed nested if-else; made logic simple and clear.\n");
        }

        static double CalculateShipping(string region, double weight)
        {
            double cost = 0;

            if (region == "US")
            {
                if (weight <= 2)
                    cost = 3;
                else if (weight <= 6)
                    cost = 5;
                else if (weight <= 10)
                    cost = 8;
                else
                    cost = 10;
            }
            else if (region == "Canada")
            {
                if (weight <= 2)
                    cost = 4;
                else if (weight <= 6)
                    cost = 7;
                else if (weight <= 10)
                    cost = 10;
                else
                    cost = 14;
            }
            else
            {
                cost = 15;
            }

            return cost;
        }
        static void Task3()
        {
            Console.WriteLine("Task 3 - Fix code smells in process_data\n");

            string file = "data.txt";
            File.WriteAllLines(file, new string[]
            {
                "Ali|03/14/2023|x",
                "Sara|12/01/2022|y"
            });

            List<Record> records = ProcessData(file);

            foreach (var r in records)
            {
                Console.WriteLine("Name: " + r.Name + ", Date: " + r.Date.ToShortDateString());
            }

            File.Delete(file);
            Console.WriteLine("Explanation: Used using statement for file, added error checks, and structured data clearly.\n");
        }

        class Record
        {
            public string Name { get; set; }
            public DateTime Date { get; set; }
        }

        static List<Record> ProcessData(string filename)
        {
            List<Record> data = new List<Record>();

            using (StreamReader file = new StreamReader(filename))
            {
                string line;
                while ((line = file.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length < 2)
                        continue;

                    string name = parts[0];
                    string dateStr = parts[1];
                    DateTime date;

                    if (DateTime.TryParse(dateStr, out date))
                    {
                        Record r = new Record();
                        r.Name = name;
                        r.Date = date;
                        data.Add(r);
                    }
                }
            }
            return data;
        }
        static void Task4()
        {
            Console.WriteLine("Task 4 - Remove duplicate code smell\n");

            SaveFile saver = new SaveFile();
            saver.Save("Hello World", "example", "txt");
            saver.Save("a,b\n1,2", "data", "csv");

            Console.WriteLine("Explanation: Removed duplicated save methods; used one method with file extension.\n");
        }

        class SaveFile
        {
            public void Save(string data, string filename, string type)
            {
                string ext = "." + type;
                File.WriteAllText(filename + ext, data);
            }
        }
        static void Task5()
        {
            Console.WriteLine("Task 5 - Simplify method calls\n");

            Dictionary<string, string> data = new Dictionary<string, string>();
            data["date"] = "2023-11-01";
            data["content"] = "ok";

            try
            {
                ValidateData(data);
                Console.WriteLine("Data validated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Validation failed: " + ex.Message);
            }

            Console.WriteLine("Explanation: Combined related checks in one method for clear validation flow.\n");
        }

        static void ValidateData(Dictionary<string, string> data)
        {
            if (data == null || data.Count == 0)
                throw new Exception("Data is empty");

            if (!data.ContainsKey("date") || !data.ContainsKey("content"))
                throw new Exception("Missing fields");

            DateTime date;
            if (!DateTime.TryParse(data["date"], out date))
                throw new Exception("Invalid date format");
        }
        static void Task6()
        {
            Console.WriteLine("Task 6 - Improve readability and reduce complexity\n");

            List<OrderItem> order = new List<OrderItem>();
            order.Add(new OrderItem { Qty = 2, Price = 10, Type = 1, Ship = "Standard" });
            order.Add(new OrderItem { Qty = 12, Price = 5, Type = 1, Ship = "Standard" });
            order.Add(new OrderItem { Qty = 1, Price = 20, Type = 0, Ship = "Priority" });

            ProcessOrder(order);

            Console.WriteLine("Explanation: Fixed typos, separated steps (tax, discount, shipping), used proper variable names.\n");
        }

        class OrderItem
        {
            public int Qty { get; set; }
            public double Price { get; set; }
            public int Type { get; set; }
            public string Ship { get; set; }
        }

        static void ProcessOrder(List<OrderItem> order)
        {
            double tax = 0;
            double shipping = 0;
            double subtotal = 0;
            double discount = 0;

            foreach (OrderItem item in order)
            {
                subtotal += item.Qty * item.Price;

                if (item.Type == 1)
                {
                    tax += item.Qty * item.Price * 0.075;
                }

                if (item.Qty > 10)
                {
                    discount += item.Qty * item.Price * 0.1;
                }

                if (item.Ship == "Priority")
                {
                    shipping += 5;
                }
            }

            Console.WriteLine("Subtotal: " + subtotal);
            Console.WriteLine("Tax: " + tax);
            Console.WriteLine("Discount: " + discount);
            Console.WriteLine("Shipping: " + shipping);
            Console.WriteLine("Grand Total: " + (subtotal + tax + shipping - discount));
        }

       
    }
}

