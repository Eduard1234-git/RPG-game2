using System;

namespace RPG_tegelased
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Battle battle = new Battle();
            battle.AddParticipant(new Mage { Name = "Gandalf", Level = 5, MaxHP = 80, HP = 80, ManaPoints = 100 });
            battle.AddParticipant(new Knight { Name = "Arthur", Level = 6, MaxHP = 120, HP = 120, ArmorRating = 15 });
            battle.AddParticipant(new Archer { Name = "Legolas", Level = 4, MaxHP = 90, HP = 90, ArrowCount = 10 });
            battle.AddParticipant(new Healer { Name = "Elrond", Level = 5, MaxHP = 70, HP = 70, HealPower = 25 });

            
            Console.WriteLine("THE BATTLE HAS BEGUN!");
          

            battle.ShowStatus();

            int round = 1;

            while (battle.AnyoneAlive())
            {
                Console.WriteLine($" \n ROUND {round,-3}  ");

                // 1. Вводим урон
                Console.Write("\nEnter the damage: ");
                string input = Console.ReadLine();
                int damage;

                if (int.TryParse(input, out damage) && damage > 0)
                {
                    battle.DamageTarget(damage);
                }
                else
                {
                    Console.WriteLine("Incorrect input — no damage applied.");
                }

                // 2. Герои атакуют
                Console.WriteLine("\n--- Hero Attacks ---");
                battle.StartRound();

                // 3. Healer лечит
                Console.WriteLine("\n--- Healer treats ---");
                battle.HealerHeals();

                // 4. Статус после раунда
                battle.ShowStatus();

                round++;

                Console.WriteLine("\nPress Enter for the next round....");
                Console.ReadLine();
            }

           
            Console.WriteLine("ALL THE HEROES FELL IN BATTLE!");
          
        }
    }
}