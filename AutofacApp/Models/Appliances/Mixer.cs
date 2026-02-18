namespace AutofacApp.Models.Appliances
{
    public class Mixer : ApplianceBase
    {
        public Mixer() : base("Stand Mixer", "KitchenAid", 300, 349.99m)
        {
            Features = new[]
            {
                "10-speed motor",
                "5-quart stainless steel bowl",
                "Tilt-head design",
                "Includes whisk, beater, and dough hook"
            };
        }

        public override string TurnOn()
        {
            IsOn = true;
            return "Mixer is running at medium speed";
        }

        public override string TurnOff()
        {
            IsOn = false;
            return "Mixer stopped";
        }
    }
}
