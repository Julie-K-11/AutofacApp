using System.Text;
using Autofac;
using AutofacApp.Abstract;
using AutofacApp.Models.Cocktails;
using AutofacApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutofacApp.Pages
{
    public class CocktailsModel : PageModel
    {
        private readonly ILifetimeScope _scope;

        [BindProperty]
        public string DisplayMode { get; set; } = "short";

        [BindProperty]
        public bool SaveToFile { get; set; }

        public string? OutputMessage { get; set; }

        public CocktailsModel(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var cocktails = new List<ICocktail>
            {
                new Mojito(),
                new Margarita()
            };

            IOutputWriter writer = CreateWriter();
            var displayService = new CocktailDisplayService(writer);

            await displayService.DisplayMultipleAsync(cocktails, DisplayMode == "full");

            OutputMessage = GetOutput(writer);
            return Page();
        }

        private IOutputWriter CreateWriter()
        {
            if (SaveToFile)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", "cocktails.txt");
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
                return "Output saved to file: wwwroot/output/cocktails.txt";
            }
        }
    }
}