using System.Text;
using Autofac;
using AutofacApp.Abstract;
using AutofacApp.Models.Appliances;
using AutofacApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutofacApp.Pages
{
    public class AppliancesModel : PageModel
    {
        private readonly ILifetimeScope _scope;

        [BindProperty]
        public string ApplianceType { get; set; } = "CoffeeGrinder";

        [BindProperty]
        public string DisplayMode { get; set; } = "short";

        [BindProperty]
        public bool ShowDemo { get; set; }

        [BindProperty]
        public bool SaveToFile { get; set; }

        public string? OutputMessage { get; set; }

        public AppliancesModel(ILifetimeScope scope)
        {
            _scope = scope;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostDisplayAsync()
        {
            IOutputWriter writer = CreateWriter();
            var displayService = new ApplianceDisplayService(writer);

            if (ApplianceType == "All")
            {
                var appliances = GetAllAppliances();

                await writer.WriteAsync("\n=== HOME APPLIANCES ===\n");

                foreach (var appliance in appliances)
                {
                    if (DisplayMode == "full")
                    {
                        await displayService.DisplayFullInfoAsync(appliance);
                    }
                    else
                    {
                        await displayService.DisplayShortInfoAsync(appliance);
                    }

                    if (ShowDemo)
                    {
                        await displayService.DemonstrateUsageAsync(appliance);
                    }

                    await writer.WriteAsync("");
                }
            }
            else
            {
                var appliance = CreateAppliance(ApplianceType);

                if (appliance != null)
                {
                    if (DisplayMode == "full")
                    {
                        await displayService.DisplayFullInfoAsync(appliance);
                    }
                    else
                    {
                        await displayService.DisplayShortInfoAsync(appliance);
                    }

                    if (ShowDemo)
                    {
                        await displayService.DemonstrateUsageAsync(appliance);
                    }
                }
            }

            OutputMessage = GetOutput(writer);
            return Page();
        }

        public async Task<IActionResult> OnPostCompareAsync()
        {
            IOutputWriter writer = CreateWriter();
            var appliances = GetAllAppliances();

            await writer.WriteAsync("\n=== APPLIANCES COMPARISON ===\n");

            await writer.WriteAsync(string.Format("{0,-20} {1,-15} {2,-10} {3,-10}",
                "Name", "Brand", "Power (W)", "Price ($)"));
            await writer.WriteAsync(new string('?', 60));

            foreach (var appliance in appliances)
            {
                await writer.WriteAsync(string.Format("{0,-20} {1,-15} {2,-10} {3,-10:F2}",
                    appliance.Name,
                    appliance.Brand,
                    appliance.Power,
                    appliance.Price));
            }

            await writer.WriteAsync(new string('?', 60));
            await writer.WriteAsync($"\nTotal Power if all running: {appliances.Sum(a => a.Power)}W");
            await writer.WriteAsync($"Total Cost: ${appliances.Sum(a => a.Price):F2}");
            await writer.WriteAsync($"Average Price: ${appliances.Average(a => a.Price):F2}");
            await writer.WriteAsync($"Average Power: {appliances.Average(a => a.Power):F0}W");

            var mostExpensive = appliances.OrderByDescending(a => a.Price).First();
            var leastExpensive = appliances.OrderBy(a => a.Price).First();
            var mostPowerful = appliances.OrderByDescending(a => a.Power).First();

            await writer.WriteAsync($"\n--- Statistics ---");
            await writer.WriteAsync($"Most Expensive: {mostExpensive.Brand} {mostExpensive.Name} (${mostExpensive.Price:F2})");
            await writer.WriteAsync($"Most Affordable: {leastExpensive.Brand} {leastExpensive.Name} (${leastExpensive.Price:F2})");
            await writer.WriteAsync($"Most Powerful: {mostPowerful.Brand} {mostPowerful.Name} ({mostPowerful.Power}W)");

            OutputMessage = GetOutput(writer);
            return Page();
        }

        private List<IAppliance> GetAllAppliances()
        {
            return new List<IAppliance>
            {
                new Mixer(),
                new Blender()
            };
        }

        private IAppliance? CreateAppliance(string type)
        {
            return type switch
            {
                "Mixer" => new Mixer(),
                "Blender" => new Blender(),
                _ => null
            };
        }

        private IOutputWriter CreateWriter()
        {
            if (SaveToFile)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", "appliances.txt");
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
                return "Output saved to file: wwwroot/output/appliances.txt";
            }
        }
    }
}
