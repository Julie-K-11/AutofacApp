using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class ApplianceDisplayService : IApplianceDisplayService
    {
        private readonly IOutputWriter _outputWriter;

        public ApplianceDisplayService(IOutputWriter outputWriter)
        {
            _outputWriter = outputWriter;
        }

        public async Task DisplayShortInfoAsync(IAppliance appliance)
        {
            await _outputWriter.WriteAsync(appliance.GetShortInfo());
        }

        public async Task DisplayFullInfoAsync(IAppliance appliance)
        {
            await _outputWriter.WriteAsync(appliance.GetFullInfo());
        }

        public async Task DemonstrateUsageAsync(IAppliance appliance)
        {
            await _outputWriter.WriteAsync("\nDEMONSTRATION");
            await DisplayFullInfoAsync(appliance);
            await _outputWriter.WriteAsync("\n" + appliance.TurnOn());
            await Task.Delay(1000);
            await _outputWriter.WriteAsync(appliance.TurnOff() + "\n");
        }
    }
}
