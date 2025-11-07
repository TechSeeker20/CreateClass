using System;

class ATM
{
    static void Main(string[] args)
    {
        double balance = 10000;
        int pin = 1234;
        int enteredPin;
        int choice;
        double amount;

        Console.WriteLine("----------- WELCOME TO VISHAL BANK ------------");
        Console.Write("ENTER YOUR 4-DIGIT PIN: ");
        enteredPin = Convert.ToInt32(Console.ReadLine());

        if (enteredPin == pin)
        {
            do
            {
                Console.WriteLine("\n------------ ATM MENU --------------");
                Console.WriteLine("1. CHECK BALANCE");
                Console.WriteLine("2. DEPOSIT MONEY");
                Console.WriteLine("3. WITHDRAW MONEY");
                Console.WriteLine("4. EXIT");
                Console.Write("ENTER YOUR CHOICE: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"Your current balance is: ₹{balance}");
                        break;

                    case 2:
                        Console.Write("Enter amount to deposit: ₹");
                        amount = Convert.ToDouble(Console.ReadLine());
                        balance += amount;
                        Console.WriteLine($"₹{amount} deposited successfully!");
                        break;

                    case 3:
                        Console.Write("Enter amount to withdraw: ₹");
                        amount = Convert.ToDouble(Console.ReadLine());
                        if (amount <= balance)
                        {
                            balance -= amount;
                            Console.WriteLine($"Please collect your cash: ₹{amount}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient balance!");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Thank you for using Vishal Bank ATM!");
                        break;

                    default:
                        Console.WriteLine("Please enter a valid choice!");
                        break;
                }

            } while (choice != 4);
        }
    }
}
