namespace AutofacApp.Abstract
{
    public interface IGameCharacterDisplayService
    {
        Task DisplayCharacterInfoAsync(IGameCharacter character);
        Task DisplayAttackAsync(IGameCharacter character);
        Task DisplayBattleAsync(IGameCharacter attacker, IGameCharacter defender);
    }
}
