namespace AutofacApp.Abstract
{
    public interface IApplianceDisplayService
    {
        Task DisplayShortInfoAsync(IAppliance appliance);
        Task DisplayFullInfoAsync(IAppliance appliance);
        Task DemonstrateUsageAsync(IAppliance appliance);
    }
}
