namespace AutofacApp.Models.Shape
{
    public class Circle : ShapeBase
    {
        public double Radius { get; set; }

        public override string Name => "Circle";
        public override double Area => Math.PI * Radius * Radius;
        public override double Perimeter => 2 * Math.PI * Radius;

        public Circle(double radius, string color = "Black")
        {
            Radius = radius;
            Color = color;
        }
    }
}
