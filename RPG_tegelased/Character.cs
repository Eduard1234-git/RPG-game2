using System;

namespace RPG_tegelased
{
    abstract class Character : IWarrior
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int MaxHP { get; set; }

        private int _hp;
        public int HP
        {
            get { return _hp; }
            set
            {
                if (value < 0) _hp = 0;
                else if (value > MaxHP) _hp = MaxHP;
                else _hp = value;
            }
        }

        public bool IsAlive => HP > 0;

        public virtual void TakeDamage(int damage)
        {
            HP -= damage;
            Console.WriteLine($"{Name} receives {damage} the damage. HP: {HP}/{MaxHP}");
        }

        public string GetStatus()
        {
            return $"{Name} (Lv.{Level}) — HP: {HP}/{MaxHP}";
        }

        public abstract void Attack();
    }
}