


using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Principal;

namespace banking_application
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("                                                  peoples bank                                                   ");
            Console.WriteLine("*****************************************************************************************************************");
            Console.WriteLine("                                          welcome to the peoples bank                                                ");
            Console.WriteLine("*****************************************************************************************************************");







            Console.WriteLine("srilankan number1 bank ");
            string bankName = "peoples bank";
            string accountHoldername = "kavin";
            Console.WriteLine("account holder name : " + accountHoldername);
            int accountNumber = 456789;
            Console.WriteLine(" account number : " + accountNumber);
            decimal accountBalance = 100.75m;
            Console.WriteLine(" account balance :" + accountBalance);






            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();
            Console.WriteLine("Hello, " + name + "!");
            Console.WriteLine("Enter your opening balance:");
            double balance = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Your opening balance is: " + balance);




            Console.WriteLine("Account Holder: " + name + "\nAccount Number:" + accountNumber + "\nBalance:" + balance);
            Console.WriteLine("Account Holder: " + name);
            Console.WriteLine("Account Number:" + accountNumber);
            Console.WriteLine("Balance: " + balance);
            Console.WriteLine("Balance:{0.F2} ", balance);
            Console.Clear();
        }




/*
                bool running = true;
       
                 while (running)
                 {

                     Console.WriteLine("=== Banking App Menu ===");
                     Console.WriteLine("1. View Account");
                     Console.WriteLine("2. Check Balance");
                     Console.WriteLine("3. Deposit");
                     Console.WriteLine("4. Withdraw");
                     Console.WriteLine("5. Exit");


                     Console.Write("Enter your choice (1-5): ");
                     string input = Console.ReadLine();


                     int choice;
                     if (int.TryParse(input, out choice))
                     {

                         switch (choice)
                         {
                             case 1:
                                 Console.WriteLine("Showing account details...");
                                 break;
                             case 2:
                                 Console.WriteLine("Your balance is $1000");
                                 break;
                             case 3:
                                 Console.WriteLine("Deposit selected.");
                                 break;
                             case 4:
                                 Console.WriteLine("Withdraw selected.");
                                 break;
                             case 5:
                                 Console.WriteLine("Exiting the app. Goodbye!");
                                 running = false;
                                 break;
                             default:
                                 Console.WriteLine("Invalid choice. Please try again.");
                                 break;
                         }
                     }
                     else
                     {
                         Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                     }

                     Console.WriteLine(); 
                 }
             
*/
            /*
                            Account account = new Account


                               {
                                  AccountHolder = "KAVIN",
                                  AccountNumber = "789",
                                  Balance = 100000.00
                              };

                              Console.WriteLine("Menu:");
                              Console.WriteLine("1. Show Account Details");
                              Console.WriteLine("2. Show Balance");
                              Console.WriteLine("3. Deposit");
                              Console.WriteLine("4. Withdraw");
                              Console.Write("Enter your choice: ");

                              int choice = Convert.ToInt32(Console.ReadLine());

                              switch (choice)
                              {
                                  case 1:
                                      Console.WriteLine($"Account Holder: {account.AccountHolder}");
                                      Console.WriteLine($"Account Number: {account.AccountNumber}");
                                      Console.WriteLine($"Balance: {account.Balance:F2}");
                                      break;

                                  case 2:
                                      Console.WriteLine($"Balance: {account.Balance:F2}");
                                      break;

                                  case 3:
                                      Console.Write("Enter deposit amount: ");
                                      double depositAmount = Convert.ToDouble(Console.ReadLine());
                                      account.Deposit(depositAmount);
                                      break;

                                  case 4:
                                      Console.Write("Enter withdrawal amount: ");
                                      double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                                      account.Withdraw(withdrawAmount);
                                      break;

                                  default:
                                      Console.WriteLine("Invalid choice! Please try again.");
                                      break;
                              }
                          }
                      }
                       */






            class BankingAPP
        {
            static void Main()
            {
                double balance = 10000.00;

                Console.Write("Enter deposit amount: ");

                string depositInput = Console.ReadLine();

                double depositAmount = Convert.ToDouble(depositInput);

                if (depositAmount > 0)
                {
                    balance += depositAmount;

                    Console.WriteLine("Updated Balance: " + balance.ToString("F2"));
                }
                else
                {
                    Console.WriteLine("Invalid deposit amount. Please enter a positive value.");
                }
            }

        } }



    /*


                             Console.Write("Enter withdrawal amount: ");
                              double withdrawAmount = Convert.ToDouble(Console.ReadLine());

                              if (withdrawAmount > 0)
                              {
                                  if (withdrawAmount <= Balance)
                                  {
                                     Balance -= withdrawAmount;
                                      Console.WriteLine($"Withdrawal successful! Remaining Balance.Balance:F2}");
                                  }
                                  else
                                  {
                                      Console.WriteLine("Insufficient balance! Withdrawal cannot be processed.");
                                  }
                              }
                              else
                              {
                                  Console.WriteLine("Invalid withdrawal amount! Please enter a value greater than zero.");
                              }

    

               




   */

       /*     Console.Write("\nEnter withdrawal amount: ");
            string withdrawInput = Console.ReadLine();
            double withdrawAmount = Convert.ToDouble(withdrawInput);

            if (withdrawAmount > 0)
            {
                if (withdrawAmount <= balance)
                {
                    balance -= withdrawAmount;

                    Console.WriteLine("withdrawal successfull");
                    Console.WriteLine("reamaing balance");
                }
                else
                {
                    Console.WriteLine("Insufficient balance! Withdrawal cannot be processed.");
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount! Please enter a value greater than zero.");
            }

*/

         /*   bool exit = false;

            do
            {
                Console.Clear();
                Console.WriteLine("=== Banking Application Menu ===");
                Console.WriteLine("1. Display Account Details");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Displaying account details...");
                        break;
                    case "2":
                        Console.WriteLine("Deposit feature...");
                        break;
                    case "3":
                        Console.WriteLine("Withdraw feature...");
                        break;
                    case "4":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (exit)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                }

            } while (!exit);

            Console.WriteLine("Thank you for using the Banking Application!");



            static void ShowWelcomeMessage()
            {
                Console.WriteLine("=== Welcome to My Bank ===");
                Console.WriteLine("Your trusted banking partner!");
            }

            static void ShowMenu()
            {
                Console.Clear();
                Console.WriteLine("=== Banking Menu ===");
                Console.WriteLine("1. View Account Details");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice:");
            }
        }





        class bankingAPP


        {
            static double balance = 10000.00;

            static void Main()
            {
                DepositMoney();
                WithdrawMoney();
                ShowAccountDetails();
            }


            static void ShowAccountDetails()
            {
                Console.WriteLine("\n--- Account Details ---");
                Console.WriteLine("Current Balance: $" + balance);
            }

            static void DepositMoney()
            {
                Console.Write("Enter deposit amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                balance += amount;


                Console.WriteLine("Deposit successful!");
                Console.WriteLine("New Balance: $" + balance);
            }

            static void WithdrawMoney()
            {
                Console.Write("Enter withdrawal amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine("Withdrawal successful!");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }

                Console.WriteLine("Current Balance: $" + balance);


            }
        }
    }


    */

    

    namespace BankAccount
    {

        class BankAccount
        {

            public string AccountHolder { get; set; }
            public string AccountNumber { get; set; }
            public double Balance { get; set; }


            public BankAccount(string holder, string number, double balance)
            {
                AccountHolder = holder;
                AccountNumber = number;
                Balance = balance;
            }


            public void PrintDetails()
            {
                Console.WriteLine("Bank Account Details");
                Console.WriteLine("---------------------");
                Console.WriteLine("Account Holder : " + AccountHolder);
                Console.WriteLine("Account Number : " + AccountNumber);
                Console.WriteLine("Balance        : $" + Balance);
            }
        }

        class Program
        {
            static void Main(string[] args)
            {

                BankAccount account1 = new BankAccount(
                    "nimal",
                    "10001003014130",
                     50000
                );


                account1.PrintDetails();

                Console.ReadLine();
            }
        }

                            }
               

               class BankAccount2
                    {

                        private decimal balance;


                        public BankAccount2(decimal initialBalance)
                        {
                            balance = initialBalance;
                        }


                        public decimal Balance
                        {
                            get { return balance; }
                        }


                        public void Deposit(decimal amount)
                        {
                            if (amount > 0)
                            {
                                balance += amount;
                                Console.WriteLine($"Deposited: {amount:C}");
                            }
                            else
                            {
                                Console.WriteLine("Invalid deposit amount.");
                            }
                        }


                        public bool Withdraw(decimal amount)
                        {
                            if (amount > 0 && amount <= balance)
                            {
                                balance -= amount;
                                Console.WriteLine($"Withdrawn: {amount:C}");
                                return true;
                            }
                            else
                            {
                                Console.WriteLine("Insufficient funds or invalid amount.");
                                return false;
                            }
                        }
                    }

                    class Program1
                    {
                        static void Main()
                        {
                            BankAccount2 account = new BankAccount2(1000);

                            bool running = true;

                            while (running)
                            {
                                Console.WriteLine("\n=== BANK MENU ===");
                                Console.WriteLine("1. Deposit");
                                Console.WriteLine("2. Withdraw");
                                Console.WriteLine("3. Check Balance");
                                Console.WriteLine("4. Exit");
                                Console.Write("Choose an option: ");

                                string choice = Console.ReadLine();

                                switch (choice)

                                   {
                                    case "1":
                                        Console.Write("Enter deposit amount: ");
                                        decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
                                        account.Deposit(depositAmount);
                                        break;


                                    case "2":
                                        Console.Write("Enter withdrawal amount: ");
                                        decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());

                                        bool success = account.Withdraw(withdrawAmount);

                                        if (success)
                                        {
                                            Console.WriteLine("Withdrawal successful.");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Withdrawal failed.");
                                        }

                                        break;

                                    case "3":
                                        Console.WriteLine($"Current Balance: {account.Balance:C}");
                                        break;

                                    case "4":
                                        running = false;
                                        Console.WriteLine("Goodbye!");
                                        break;

                                    default:
                                        Console.WriteLine("Invalid option.");
                                        break;
                                }
                            }
                        }
                    }
                


               

namespace BankingApp
        {
           
            class BankAccount
            {
               
                public string AccountHolder { get; set; }
                public string AccountNumber { get; set; }

                
                private decimal Balance;

                private List<string> Transactions = new List<string>();

               
                public BankAccount(string holder, string number, decimal balance)
                {
                    AccountHolder = holder;
                    AccountNumber = number;
                    Balance = balance;
                }

                
                public void ShowDetails()
                {
                    Console.WriteLine("\n--- Account Details ---");
                    Console.WriteLine("Account Holder : " + AccountHolder);
                    Console.WriteLine("Account Number : " + AccountNumber);
                    Console.WriteLine("Balance        : $" + Balance);
                }

              
                public void Deposit(decimal amount)
                {
                    if (amount > 0)
                    {
                        Balance += amount;

                       
                        Transactions.Add("Deposited $" + amount);

                        Console.WriteLine("Deposit successful.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid deposit amount.");
                    }
                }

              
                public bool Withdraw(decimal amount)
                {
                    if (amount > 0 && amount <= Balance)
                    {
                        Balance -= amount;

                       
                        Transactions.Add("Withdrew $" + amount);

                        Console.WriteLine("Withdrawal successful.");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance or invalid amount.");
                        return false;
                    }
                }

               
                public void ShowTransactions()
                {
                    Console.WriteLine("\n--- Transaction History ---");

                    if (Transactions.Count == 0)
                    {
                        Console.WriteLine("No transactions yet.");
                    }
                    else
                    {
                        foreach (string transaction in Transactions)
                        {
                            Console.WriteLine(transaction);
                        }
                    }
                }
            }

            class Program
            {
                static void Main(string[] args)
                {
                   
                    BankAccount account = new BankAccount(
                        "nimal",
                        "10001003014130",
                        50000
                    );

                    int choice;

                    do
                    {
                        Console.WriteLine("\n===== BANK MENU =====");
                        Console.WriteLine("1. Show Account Details");
                        Console.WriteLine("2. Deposit Money");
                        Console.WriteLine("3. Withdraw Money");
                        Console.WriteLine("4. Show Transactions");
                        Console.WriteLine("5. Exit");
                        Console.Write("Enter choice: ");

                        choice = Convert.ToInt32(Console.ReadLine());

                        switch (choice)
                        {
                            case 1:
                                account.ShowDetails();
                                break;

                            case 2:
                                Console.Write("Enter deposit amount: ");
                                decimal depositAmount =
                                    Convert.ToDecimal(Console.ReadLine());

                               
                                account.Deposit(depositAmount);
                                break;

                            case 3:
                                Console.Write("Enter withdraw amount: ");
                                decimal withdrawAmount =
                                    Convert.ToDecimal(Console.ReadLine());

                                
                                bool success =
                                    account.Withdraw(withdrawAmount);

                                if (!success)
                                {
                                    Console.WriteLine("Withdrawal failed.");
                                }

                                break;

                            case 4:
                                account.ShowTransactions();
                                break;

                            case 5:
                                Console.WriteLine("Thank you for using the bank system.");
                                break;

                            default:
                                Console.WriteLine("Invalid choice.");
                                break;
                        }

                    } while (choice != 5);
                }
            }
        }
    } 











 