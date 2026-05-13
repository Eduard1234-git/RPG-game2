using System;
using System.Xml.Linq;

namespace RPG_tegelased
{
    class Healer : Character
    {
        public int HealPower { get; set; }

        public void HealAlly(Character ally)
        {
            ally.HP += HealPower;
            Console.WriteLine($"{Name} attacks  {ally.Name} on {HealPower} HP!");
        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} hits with a staff! (-5 HP)");
        }
    }
}