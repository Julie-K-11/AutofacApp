namespace AutofacApp.Models.Appliances
{
    public class Blender : ApplianceBase
    {
        public Blender() : base("High-Speed Blender", "Vitamix", 1200, 449.99m)
        {
            Features = new[]
            {
                "Variable speed control",
                "2.0L BPA-free container",
                "Self-cleaning",
                "Pulse feature"
            };
        }

        public override string TurnOn()
        {
            IsOn = true;
            return "Blender is blending at high speed";
        }

        public override string TurnOff()
        {
            IsOn = false;
            return "Blender stopped";
        }
    }
}
