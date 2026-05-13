using System;
using System.Xml.Linq;

namespace RPG_tegelased
{
    class Knight : Character
    {
        public int ArmorRating { get; set; }

        private static Random rnd = new Random();

        public override void TakeDamage(int damage)
        {
            int finalDamage = damage;
            bool isBlocked = rnd.Next(2) == 0;

            if (isBlocked)
            {
                finalDamage = Math.Max(0, damage - ArmorRating);
                Console.WriteLine($"{Name} Blocks the blow! The armor absorbed some of the damage.");
            }
            else
            {
                Console.WriteLine($"{Name} Couldn't block the punch!");
            }

            HP -= finalDamage;
            Console.WriteLine($"{Name} receives {finalDamage} the damage. HP: {HP}/{MaxHP}");
        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} He's attacking with a sword! (-12 HP)");
        }
    }
}
