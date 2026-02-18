namespace AutofacApp.Models.Characters
{
    public class Knight : GameCharacterBase
    {
        public Knight(string name) : base(name, "Knight", 120)
        {
            Attack = 22;
            Defense = 15;
            Weapon = "Greatsword";
        }

        public override string PerformAttack()
        {
            return $"{Name} strikes with mighty {Weapon} dealing {Attack} damage";
        }
    }
}
