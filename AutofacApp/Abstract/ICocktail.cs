namespace AutofacApp.Abstract
{
    public interface ICocktail
    {
        string Name { get; }
        string Type { get; }
        List<string> Ingredients { get; }
        string Recipe { get; }
        int AlcoholPercentage { get; }

        string GetShortInfo();
        string GetFullInfo();
    }
}
