using System;
using System.Xml.Linq;

namespace RPG_tegelased
{
    class Archer : Character
    {
        public int ArrowCount { get; set; }

        public override void Attack()
        {
            if (ArrowCount > 0)
            {
                Console.WriteLine($"{Name} He shoots an arrow! (-10 HP)");
                ArrowCount--;
            }
            else
            {
                Console.WriteLine($"{Name} Has no arrows! He attacks with his fists (-2 HP)");
            }
        }
    }
}
