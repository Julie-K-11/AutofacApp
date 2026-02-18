namespace AutofacApp.Models.Cocktails
{
    public class Margarita : CocktailBase
    {
        public Margarita() : base("Margarita", "Classic", 15)
        {
            Ingredients = new List<string>
            {
                "50ml Tequila",
                "25ml Triple Sec",
                "25ml Fresh Lime Juice",
                "Salt for rim"
            };
            Recipe = @"
1. Rim glass with salt
2. Shake tequila, triple sec, and lime juice with ice
3. Strain into prepared glass
4. Garnish with lime wheel";
        }
    }
}