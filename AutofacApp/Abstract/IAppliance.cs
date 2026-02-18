namespace AutofacApp.Abstract
{
    public interface IAppliance
    {
        string Name { get; }
        string Brand { get; }
        int Power { get; }
        decimal Price { get; }
        string[] Features { get; }

        string GetShortInfo();
        string GetFullInfo();
        string TurnOn();
        string TurnOff();
    }
}
