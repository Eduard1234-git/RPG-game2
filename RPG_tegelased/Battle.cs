using System;
using System.Collections.Generic;

namespace RPG_tegelased
{
    class Battle
    {
        public List<Character> participants = new List<Character>();

        public void AddParticipant(Character c)
        {
            participants.Add(c);
        }

        // Проверяет есть ли живые герои
        public bool AnyoneAlive()
        {
            foreach (Character c in participants)
            {
                if (c.IsAlive) return true;
            }
            return false;
        }

        // Все живые герои атакуют по очереди
        public void StartRound()
        {
            foreach (Character c in participants)
            {
                if (c.IsAlive)
                    c.Attack();
            }
        }

        // Наносит урон выбранному герою
        public void DamageTarget(int damage)
        {
            Console.WriteLine("\nChoose a goal:");
            List<Character> alive = new List<Character>();

            foreach (Character c in participants)
            {
                if (c.IsAlive)
                {
                    alive.Add(c);
                    Console.WriteLine($"{alive.Count}. {c.Name} ({c.GetType().Name}) — HP: {c.HP}/{c.MaxHP}");
                }
            }

            Console.Write("Enter the number: ");
            string input = Console.ReadLine();
            int choice;

            if (int.TryParse(input, out choice) && choice >= 1 && choice <= alive.Count)
            {
                alive[choice - 1].TakeDamage(damage);
            }
            else
            {
                Console.WriteLine("Wrong choice — no damage applied.");
            }
        }


public void HealerHeals()
    {
        Random rnd = new Random();

        // 1. Ищем первого живого лекаря в списке
        var healer = participants.OfType<Healer>().FirstOrDefault(h => h.IsAlive);

        if (healer == null)
        {
            Console.WriteLine("The Healer is dead — there is no one to heal!");
            return;
        }

        // 2. Собираем список живых союзников (все, кто жив и НЕ этот лекарь)
        var aliveAllies = participants.Where(c => c.IsAlive && c != healer).ToList();

        // 3. Если есть кого лечить — лечим случайного
        if (aliveAllies.Any())
        {
            var target = aliveAllies[rnd.Next(aliveAllies.Count)];
            healer.HealAlly(target);
        }
    }

    public void ShowStatus()
        {
            Console.WriteLine("\n=== TEAM STATUS ===");
            foreach (var c in participants)
            {
                Console.WriteLine(c.IsAlive ? c.GetStatus() : $"{c.Name} — is dead");
            }
        }
    }
}