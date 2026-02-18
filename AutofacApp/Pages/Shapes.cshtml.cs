using System.Text;
using Autofac;
using AutofacApp.Abstract;
using AutofacApp.Models.Cocktails;
using AutofacApp.Models.Shape;
using AutofacApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutofacApp.Pages
{
    public class ShapesModel : PageModel
    {
        private readonly ILifetimeScope _scope;
        private static List<IShape> _shapes = new();

        [BindProperty]
        public string ShapeType { get; set; } = "Circle";

        [BindProperty]
        public string Color { get; set; } = "Black";

        [BindProperty]
        public double Radius { get; set; }

        [BindProperty]
        public double Width { get; set; }

        [BindProperty]
        public double Height { get; set; }

        [BindProperty]
        public string DisplayMode { get; set; } = "short";

        [BindProperty]
        public bool SaveToFile { get; set; }

        public string? OutputMessage { get; set; }
        public int ShapeCount => _shapes.Count;

        public ShapesModel(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAddShapeAsync()
        {
            IShape? shape = ShapeType switch
            {
                "Circle" => new Circle(Radius, Color),
                "Rectangle" => new Rectangle(Width, Height, Color),
                _ => null
            };

            if (shape != null)
            {
                _shapes.Add(shape);
                OutputMessage = $"Added {shape.Name} ({Color}) to collection!";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDisplayAsync()
        {
            if (_shapes.Count == 0)
            {
                OutputMessage = "No shapes in collection. Please add some shapes first.";
                return Page();
            }

            IOutputWriter writer = CreateWriter();

            await writer.WriteAsync("\nShapes Collection\n");

            foreach (var shape in _shapes)
            {
                if (DisplayMode == "full")
                {
                    await writer.WriteAsync(shape.GetFullInfo());
                }
                else
                {
                    await writer.WriteAsync(shape.GetShortInfo());
                }
                await writer.WriteAsync("");
            }

            await writer.WriteAsync("\n--- SUMMARY ---");
            await writer.WriteAsync($"Total shapes: {_shapes.Count}");
            await writer.WriteAsync($"Total area: {_shapes.Sum(s => s.Area):F2}");
            await writer.WriteAsync($"Total perimeter: {_shapes.Sum(s => s.Perimeter):F2}");

            OutputMessage = GetOutput(writer);
            return Page();
        }

        public IActionResult OnPostClear()
        {
            _shapes.Clear();
            OutputMessage = "All shapes cleared from collection.";
            return Page();
        }

        private IOutputWriter CreateWriter()
        {
            if (SaveToFile)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", "shapes.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                return new FileOutputWriter(filePath);
            }
            else
            {
                return new StringOutputWriter();
            }
        }

        private string GetOutput(IOutputWriter writer)
        {
            if (!SaveToFile && writer is StringOutputWriter stringWriter)
            {
                return stringWriter.GetOutput();
            }
            else
            {
                return "Output saved to file: wwwroot/output/shapes.txt";
            }
        }
    }
}
