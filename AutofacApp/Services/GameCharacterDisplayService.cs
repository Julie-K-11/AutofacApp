using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class GameCharacterDisplayService : IGameCharacterDisplayService
    {
        private readonly IOutputWriter _outputWriter;

        public GameCharacterDisplayService(IOutputWriter outputWriter)
        {
            _outputWriter = outputWriter;
        }

        public async Task DisplayCharacterInfoAsync(IGameCharacter character)
        {
            await _outputWriter.WriteAsync(character.GetInfo());
        }

        public async Task DisplayAttackAsync(IGameCharacter character)
        {
            await _outputWriter.WriteAsync(character.PerformAttack());
        }

        public async Task DisplayBattleAsync(IGameCharacter attacker, IGameCharacter defender)
        {
            await _outputWriter.WriteAsync("\nBattle begin\n");
            await DisplayCharacterInfoAsync(attacker);
            await DisplayCharacterInfoAsync(defender);

            await _outputWriter.WriteAsync("\nAttack");
            await DisplayAttackAsync(attacker);

            defender.TakeDamage(attacker.Attack);
            await _outputWriter.WriteAsync($"{defender.Name} takes damage! Health: {defender.Health}\n");
        }
    }
}
