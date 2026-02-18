using AutofacApp.Abstract;

namespace AutofacApp.Models.Characters
{
    public abstract class GameCharacterBase : IGameCharacter
    {
        public string Name { get; set; }
        public string CharacterClass { get; set; }
        public int Health { get; set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        public string Weapon { get; protected set; }

        protected GameCharacterBase(string name, string characterClass, int health)
        {
            Name = name;
            CharacterClass = characterClass;
            Health = health;
            Weapon = "Bare Hands";
        }

        public virtual string GetInfo()
        {
            return $@"
                    Character: {Name,-26}
                    Class: {CharacterClass,-30}
                    Health: {Health,-29}
                    Attack: {Attack,-29}
                    Defense: {Defense,-28}
                    Weapon: {Weapon,-29}
                    ";
        }

        public abstract string PerformAttack();

        public virtual void TakeDamage(int damage)
        {
            int actualDamage = Math.Max(0, damage - Defense);
            Health -= actualDamage;
            if (Health < 0) Health = 0;
        }
    }
}
