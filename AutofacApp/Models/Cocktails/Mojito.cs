namespace AutofacApp.Models.Cocktails
{
    public class Mojito : CocktailBase
    {
        public Mojito() : base("Mojito", "Classic", 10)
        {
            Ingredients = new List<string>
            {
                "50ml White Rum",
                "20ml Fresh Lime Juice",
                "6 Mint Leaves",
                "2 tsp Sugar",
                "Soda Water"
            };
            Recipe = @"
1. Muddle mint leaves with sugar and lime juice
2. Add rum and fill glass with ice
3. Top with soda water
4. Garnish with mint sprig and lime wedge";
        }
    }
}
