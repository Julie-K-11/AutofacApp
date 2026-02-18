namespace AutofacApp.Abstract
{
    public interface IGameCharacter
    {
        string Name { get; }
        string CharacterClass { get; }
        int Health { get; set; }
        int Attack { get; }
        int Defense { get; }
        string Weapon { get; }

        string GetInfo();
        string PerformAttack();
        void TakeDamage(int damage);
    }
}
