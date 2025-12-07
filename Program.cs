//using System.ComponentModel.DataAnnotations;
//using System.Diagnostics;

//Console.WriteLine("Enter the reading goal for week:");
//int week = int.Parse(Console.ReadLine());
//Console.WriteLine("Enter read hours for each day:");
//int[] allDays = new int[7];
//string[] days =  ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
//int totalHour = 0;
//for (int i = 0; i <= 6; i++)
//{
//    Console.WriteLine($"Day {i + 1}:");
//    int eachDay = int.Parse(Console.ReadLine());
//    allDays[i] = eachDay;
//}
//foreach (int day in allDays)
//{
//    totalHour += day;
//}
//Console.WriteLine(totalHour);
//if (totalHour >= week)
//    Console.WriteLine("Congrats! You have accomplished your goal!");
//else
//    Console.WriteLine("Sorry, you couldn't achieve your goal.");
//int maxHour = allDays.Max();
//int index = 0;
//for(int i = 0; i <= allDays.Length-1; i++)
//{
//    if(allDays[i] == maxHour)
//    {
//         index=i;
//    }
//}
//Console.WriteLine($"{days[index]} had the most reading with {maxHour}.");
float balance = 0;
bool running = true;
List<string> transactionHistory = new List<string>();
List<float> deposits = new List<float>();
List<float> withdrawals = new List<float>();
float initialBalance = 0;
while (running)
{
    Console.WriteLine("\n=== Bank Balance Management ===");
    Console.WriteLine("1. Show balance");
    Console.WriteLine("2. Add balance");
    Console.WriteLine("3. Withdraw balance");
    Console.WriteLine("4. Show transaction history");
    Console.WriteLine("5. Show the monthly stat");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.WriteLine($"\nCurrent balance: ${balance}");
            break;
        case "2":
            Console.Write("Enter amount to add: ");
            if (float.TryParse(Console.ReadLine(), out float depositAmount))
            {
                if (depositAmount > 0)
                {
                    balance += depositAmount;
                    deposits.Add(depositAmount);
                    transactionHistory.Add($"{DateTime.Now:dd-MM-yyyy HH:mm:ss} - Deposit: +${depositAmount} - Balance: ${balance}");
                    Console.WriteLine($"${depositAmount} added successfully!");
                    Console.WriteLine($"New balance: ${balance}");
                }
                else
                {
                    Console.WriteLine("Amount must be positive!");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
            break;
        case "3":
            Console.Write("Enter amount to withdraw: ");
            if (float.TryParse(Console.ReadLine(), out float withdrawAmount))
            {
                if (withdrawAmount > 0)
                {
                    if (balance >= withdrawAmount)
                    {
                        balance -= withdrawAmount;
                        withdrawals.Add(withdrawAmount);
                        transactionHistory.Add($"{DateTime.Now:dd-MM-yyyy HH:mm:ss} - Withdrawal: -${withdrawAmount} - Balance: ${balance}");
                        Console.WriteLine($"${withdrawAmount} withdrawn successfully!");
                        Console.WriteLine($"New balance: ${balance}");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance!");
                    }
                }
                else
                {
                    Console.WriteLine("Amount must be positive!");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
            break;
        case "4":
            Console.WriteLine("\n=== Transaction History ===");
            if (transactionHistory.Count > 0)
            {
                foreach (string transaction in transactionHistory)
                {
                    Console.WriteLine(transaction);
                }
            }
            else
            {
                Console.WriteLine("No transactions yet.");
            }
            break;
        case "5":
            Console.WriteLine("\n=== Monthly Statistics ===");

            float totalDeposits = 0;
            foreach (float deposit in deposits)
            {
                totalDeposits += deposit;
            }
            Console.WriteLine($"Total deposits this month: ${totalDeposits}");

            float totalWithdrawals = 0;
            foreach (float withdrawal in withdrawals)
            {
                totalWithdrawals += withdrawal;
            }
            Console.WriteLine($"Total withdrawals this month: ${totalWithdrawals}");

            int totalTransactions = deposits.Count + withdrawals.Count;
            Console.WriteLine($"Total number of transactions: {totalTransactions}");

            float balanceChange = balance - initialBalance;
            if (balanceChange > 0)
            {
                Console.WriteLine("Month ended with a positive result");
            }
            else if (balanceChange < 0)
            {
                Console.WriteLine("Month ended with a negative result");
            }
            else
            {
                Console.WriteLine("Month ended with a negative result");
            }

            if (deposits.Count > 0)
            {
                float largestDeposit = deposits[0];
                foreach (float deposit in deposits)
                {
                    if (deposit > largestDeposit)
                    {
                        largestDeposit = deposit;
                    }
                }
                Console.WriteLine($"Largest deposit: ${largestDeposit}");
            }
            else
            {
                Console.WriteLine("No deposits this month");
            }

            if (withdrawals.Count > 0)
            {
                float largestWithdrawal = withdrawals[0];
                foreach (float withdrawal in withdrawals)
                {
                    if (withdrawal > largestWithdrawal)
                    {
                        largestWithdrawal = withdrawal;
                    }
                }
                Console.WriteLine($"Largest withdrawal: ${largestWithdrawal}");
            }
            else
            {
                Console.WriteLine("No withdrawals this month");
            }
            break;
        case "6":
            running = false;
            Console.WriteLine("Thank you for using our service!");
            break;
    }
}