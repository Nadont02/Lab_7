using System;

namespace Lab_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int n = 10;
            //Student denis =  new Student();
            //Student denis2 = new();
            //Console.WriteLine(denis);
            //denis.name = "Denis";
            //denis.age = 18;
            //denis.group = "ИСП-233";
            //denis.PrintInfo();
            //int n = 18;
            //Student Olesya = new Student();
            //Olesya.name = "Леся";
            //Olesya.age = n;
            //Olesya.group = "ИСП-233";
            //Olesya.PrintInfo();
            //Console.WriteLine($"Студент - {Olesya.name} - {Olesya.ISAdult()}");

            //Player player = new Player();
            //Console.WriteLine(player.GetHealt);
            //player.TakeDamage(101);
            //Console.WriteLine(player.GetHealt);

            //Person.Print();

            //Television television = new Television();
            //television.SetVolume(60);
            //television.SetVolume(360);



            //Student student = new Student("Никита");
            //Student student2 = new Student("Никита", 18);
            //Student student3 = new Student("Никита", 18, "ИСП-233");
            //student.PrintInfo();

            //BankAccount account = new BankAccount();
            //account.Deposit(50);
            //account.Withdraw(23);

            Console.WriteLine("Введите кол-во карт для выбора:");
            string? line = Console.ReadLine();
            if (int.TryParse(line, out int numberOfCards)) {
                foreach (string card in PickRandomCards.PickSomeCards(numberOfCards))
                {
                    Console.WriteLine(card);
                }
            }
            else {
                Console.WriteLine("Введи норм число ");
                }
        }
        //class Person
        //{
        //    static public void Print()
        //    {
        //        Console.WriteLine("Hello");
        //    }    }

    }
}
