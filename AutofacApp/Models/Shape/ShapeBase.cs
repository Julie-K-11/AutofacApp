using AutofacApp.Abstract;

namespace AutofacApp.Models.Shape
{
    public abstract class ShapeBase : IShape
    {
        public abstract string Name { get; }
        public abstract double Area { get; }
        public abstract double Perimeter { get; }
        public string Color { get; set; } = "Black";

        public virtual string GetShortInfo()
        {
            return $"{Name} ({Color}) - Area: {Area:F2}";
        }

        public virtual string GetFullInfo()
        {
            return $@"
                    Shape: {Name,-30}
                    Color: {Color,-30}
                    Area: {Area,-31:F2}
                    Perimeter: {Perimeter,-26:F2}
                    ";
        }
    }
}
