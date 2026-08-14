using System;
using System.Collections.Generic;

namespace ExpenseTrackingModule
{
    class Expense
    {
        private int ExpenseID;
        private string Category;
        private double Amount;
        private string PaymentMode;
        private DateTime ExpenseDate;

        public bool AddExpense()
        {
            try
            {
                Console.Write("Expense ID: ");
                ExpenseID = Convert.ToInt32(Console.ReadLine());

                Console.Write("Category: ");
                Category = Console.ReadLine();

                Console.Write("Amount: ");
                Amount = Convert.ToDouble(Console.ReadLine());

                if (Amount <= 0)
                {
                    throw new Exception("Amount must be greater than zero.");
                }

                Console.Write("Payment Mode: ");
                PaymentMode = Console.ReadLine();

                ExpenseDate = DateTime.Now;

                Console.WriteLine("\nExpense Added Successfully!");
                return true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter correct data.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public void DisplayExpense()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Expense ID   : " + ExpenseID);
            Console.WriteLine("Category     : " + Category);
            Console.WriteLine("Amount       : " + Amount);
            Console.WriteLine("Payment Mode : " + PaymentMode);
            Console.WriteLine("Date         : " + ExpenseDate.ToShortDateString());
            Console.WriteLine("--------------------------------");
        }

        public double GetAmount()
        {
            return Amount;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Expense> expenses = new List<Expense>();
            int choice = 0;

            do
            {
                Console.WriteLine("\n========== Expense Tracking ==========");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View Expenses");
                Console.WriteLine("3. View Total Expense");
                Console.WriteLine("4. Exit");

                Console.Write("Enter your choice: ");

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Expense expense = new Expense();

                            if (expense.AddExpense())
                            {
                                expenses.Add(expense);
                            }
                            break;

                        case 2:
                            if (expenses.Count == 0)
                            {
                                Console.WriteLine("No expenses found.");
                            }
                            else
                            {
                                Console.WriteLine("\nAll Expenses\n");

                                foreach (Expense exp in expenses)
                                {
                                    exp.DisplayExpense();
                                }
                            }
                            break;

                        case 3:
                            double total = 0;

                            foreach (Expense exp in expenses)
                            {
                                total += exp.GetAmount();
                            }

                            Console.WriteLine("\nTotal Expense = " + total);
                            break;

                        case 4:
                            Console.WriteLine("Thank You!");
                            break;

                        default:
                            Console.WriteLine("Invalid Choice.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                    choice = 0;
                }

            } while (choice != 4);

            Console.ReadKey();
        }
    }
}