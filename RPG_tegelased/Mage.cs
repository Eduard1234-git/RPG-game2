using System;
using System.Xml.Linq;

namespace RPG_tegelased
{
    class Mage : Character
    {
        public int ManaPoints { get; set; }

        public override void Attack()
        {
            Console.WriteLine($"{Name} Throws a fireball! (-15 HP)");
        }

    }
}
