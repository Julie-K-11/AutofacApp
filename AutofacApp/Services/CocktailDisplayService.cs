using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class CocktailDisplayService : ICocktailDisplayService
    {
        private readonly IOutputWriter _outputWriter;

        public CocktailDisplayService(IOutputWriter outputWriter)
        {
            _outputWriter = outputWriter;
        }

        public async Task DisplayShortInfoAsync(ICocktail cocktail)
        {
            await _outputWriter.WriteAsync(cocktail.GetShortInfo());
        }

        public async Task DisplayFullInfoAsync(ICocktail cocktail)
        {
            await _outputWriter.WriteAsync(cocktail.GetFullInfo());
        }

        public async Task DisplayMultipleAsync(List<ICocktail> cocktails, bool fullInfo = false)
        {
            await _outputWriter.WriteAsync("\nCOCKTAIL COLLECTION\n");

            foreach (var cocktail in cocktails)
            {
                if (fullInfo)
                    await DisplayFullInfoAsync(cocktail);
                else
                    await DisplayShortInfoAsync(cocktail);
            }
        }
    }
}
