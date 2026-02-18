namespace AutofacApp.Models.Characters
{
    public class Archer : GameCharacterBase
    {
        public Archer(string name) : base(name, "Archer", 70)
        {
            Attack = 20;
            Defense = 5;
            Weapon = "Longbow";
        }

        public override string PerformAttack()
        {
            return $"{Name} shoots an arrow from {Weapon} dealing {Attack} damage";
        }
    }
}
