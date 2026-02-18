using AutofacApp.Abstract;

namespace AutofacApp.Models.Cocktails
{
    public class CocktailBase : ICocktail
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public List<string> Ingredients { get; set; }
        public string Recipe { get; set; }
        public int AlcoholPercentage { get; set; }

        protected CocktailBase(string name, string type, int alcoholPercentage)
        {
            Name = name;
            Type = type;
            AlcoholPercentage = alcoholPercentage;
            Ingredients = new List<string>();
            Recipe = string.Empty;
        }

        public virtual string GetShortInfo()
        {
            return $"{Name} ({Type}) - {AlcoholPercentage}% alcohol";
        }

        public virtual string GetFullInfo()
        {
            var info = $@"
                        Cocktail: {Name}
                        Type: {Type}
                        Alcohol Content: {AlcoholPercentage}%
                        Ingredients:
                        {string.Join("\n", Ingredients.Select((ing, i) => $"  {i + 1}. {ing}"))}
                        Recipe:
                        {Recipe}
                        ";
            return info;
        }
    }
}
