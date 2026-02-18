namespace AutofacApp.Abstract
{
    public interface IShape
    {
        string Name { get; }
        double Area { get; }
        double Perimeter { get; }
        string Color { get; set; }

        string GetShortInfo();
        string GetFullInfo();
    }
}
