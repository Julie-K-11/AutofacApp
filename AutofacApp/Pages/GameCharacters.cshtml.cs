using Autofac;
using AutofacApp.Abstract;
using AutofacApp.Models.Characters;
using AutofacApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutofacApp.Pages
{
    public class GameCharactersModel : PageModel
    {
        private readonly ILifetimeScope _scope;

        [BindProperty]
        public string CharacterType { get; set; } = "Infantry";

        [BindProperty]
        public string CharacterName { get; set; } = "Hero";

        [BindProperty]
        public bool ShowAttack { get; set; }

        [BindProperty]
        public bool SaveToFile { get; set; }

        [BindProperty]
        public string Attacker { get; set; } = "Knight";

        [BindProperty]
        public string Defender { get; set; } = "Infantry";

        public string? OutputMessage { get; set; }

        public GameCharactersModel(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostDisplayAsync()
        {
            IOutputWriter writer = CreateWriter();
            var displayService = new GameCharacterDisplayService(writer);

            if (CharacterType == "All")
            {
                var characters = new List<IGameCharacter>
                {
                    new Archer("Robin"),
                    new Knight("Lancelot")
                };

                await writer.WriteAsync("\n=== ALL GAME CHARACTERS ===\n");

                foreach (var character in characters)
                {
                    await displayService.DisplayCharacterInfoAsync(character);

                    if (ShowAttack)
                    {
                        await writer.WriteAsync("\n--- Attack Demo ---");
                        await displayService.DisplayAttackAsync(character);
                        await writer.WriteAsync("");
                    }
                }
            }
            else
            {
                var character = CreateCharacter(CharacterType, CharacterName);

                if (character != null)
                {
                    await displayService.DisplayCharacterInfoAsync(character);

                    if (ShowAttack)
                    {
                        await writer.WriteAsync("\n--- Attack Demo ---");
                        await displayService.DisplayAttackAsync(character);
                    }
                }
            }

            OutputMessage = GetOutput(writer);
            return Page();
        }

        public async Task<IActionResult> OnPostBattleAsync()
        {
            IOutputWriter writer = CreateWriter();
            var displayService = new GameCharacterDisplayService(writer);

            var attackerChar = CreateCharacter(Attacker, $"{Attacker} Warrior");
            var defenderChar = CreateCharacter(Defender, $"{Defender} Guard");

            if (attackerChar != null && defenderChar != null)
            {
                await displayService.DisplayBattleAsync(attackerChar, defenderChar);
            }

            OutputMessage = GetOutput(writer);
            return Page();
        }

        private IGameCharacter? CreateCharacter(string type, string name)
        {
            return type switch
            {
                "Archer" => new Archer(name),
                "Knight" => new Knight(name),
                _ => null
            };
        }

        private IOutputWriter CreateWriter()
        {
            if (SaveToFile)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", "characters.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                return new FileOutputWriter(filePath);
            }
            else
            {
                return new StringOutputWriter();
            }
        }

        private string GetOutput(IOutputWriter writer)
        {
            if (!SaveToFile && writer is StringOutputWriter stringWriter)
            {
                return stringWriter.GetOutput();
            }
            else
            {
                return "Output saved to file: wwwroot/output/characters.txt";
            }
        }
    }
}

