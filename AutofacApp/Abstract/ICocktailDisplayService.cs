namespace AutofacApp.Abstract
{
    public interface ICocktailDisplayService
    {
        Task DisplayShortInfoAsync(ICocktail cocktail);
        Task DisplayFullInfoAsync(ICocktail cocktail);
        Task DisplayMultipleAsync(List<ICocktail> cocktails, bool fullInfo = false);
    }
}
