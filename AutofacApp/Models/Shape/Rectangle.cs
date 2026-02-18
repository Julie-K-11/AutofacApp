namespace AutofacApp.Models.Shape
{
    public class Rectangle : ShapeBase
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public override string Name => "Rectangle";
        public override double Area => Width * Height;
        public override double Perimeter => 2 * (Width + Height);

        public Rectangle(double width, double height, string color = "Black")
        {
            Width = width;
            Height = height;
            Color = color;
        }
    }
}
