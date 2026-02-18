using AutofacApp.Abstract;

namespace AutofacApp.Models.Appliances
{
    public abstract class ApplianceBase : IAppliance
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public int Power { get; set; }
        public decimal Price { get; set; }
        public string[] Features { get; set; }
        protected bool IsOn { get; set; }

        protected ApplianceBase(string name, string brand, int power, decimal price)
        {
            Name = name;
            Brand = brand;
            Power = power;
            Price = price;
            Features = Array.Empty<string>();
            IsOn = false;
        }

        public virtual string GetShortInfo()
        {
            return $"{Brand} {Name} - {Power}W - ${Price:F2}";
        }

        public virtual string GetFullInfo()
        {
            return $@"
                    Appliance: {Name,-36}
                    Brand: {Brand,-40}
                    Power: {Power,-40}W
                    Price: ${Price,-39:F2}
                    Status: {(IsOn ? "ON" : "OFF"),-39}
                    Features:
                    {string.Join("\n", Features.Select(f => $"{f,-42}"))}
                    ";
        }

        public abstract string TurnOn();
        public abstract string TurnOff();
    }
}
