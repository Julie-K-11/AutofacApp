using Autofac;
using AutofacApp.Abstract;
using AutofacApp.Services;

namespace AutofacApp.Models
{
    public class ServicesModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ConsoleOutputWriter>()
                .Named<IOutputWriter>("console")
                .InstancePerLifetimeScope();

            builder.Register(c => new FileOutputWriter(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", "log.txt")))
                .Named<IOutputWriter>("file")
                .InstancePerLifetimeScope();

            builder.RegisterType<ConsoleOutputWriter>()
                .As<IOutputWriter>()
                .InstancePerLifetimeScope();

            builder.RegisterType<CocktailDisplayService>()
                .As<ICocktailDisplayService>()
                .InstancePerLifetimeScope();

            builder.RegisterType<GameCharacterDisplayService>()
                .As<IGameCharacterDisplayService>()
                .InstancePerLifetimeScope();

            builder.RegisterType<ApplianceDisplayService>()
                .As<IApplianceDisplayService>()
                .InstancePerLifetimeScope();
        }
    }
}
