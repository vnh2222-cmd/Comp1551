using System.Text;
using FestivalManagement.Application.Services;
using FestivalManagement.ConsoleApp.Configuration;
using FestivalManagement.ConsoleApp.Controllers;
using FestivalManagement.ConsoleApp.Views;
using FestivalManagement.Infrastructure.Configuration;
using FestivalManagement.Infrastructure.Data;
using FestivalManagement.Infrastructure.Repositories;

namespace FestivalManagement.ConsoleApp;

internal static class Program
{
    /// <summary>
    /// Acts as the composition root. Concrete database, service, controller and view classes
    /// are connected here; lower layers never depend on this presentation project.
    /// </summary>
    private static async Task<int> Main()
    {
        System.Console.OutputEncoding = Encoding.UTF8;

        try
        {
            var settings = AppSettings.Load();
            var connectionFactory = new SqlServerConnectionFactory(
                new DatabaseOptions(settings.ConnectionString));

            var personRepository = new SqlServerPersonRepository(connectionFactory);
            var lookupRepository = new SqlServerLookupRepository(connectionFactory);
            var personService = new PersonService(personRepository, lookupRepository);
            var reportService = new ReportService(personRepository);

            IConsoleView view = new ConsoleView();
            var controller = new ConsoleController(view, personService, reportService);
            await controller.RunAsync();
            return 0;
        }
        catch (Exception exception)
        {
            System.Console.Error.WriteLine(
                $"The application could not start. {exception.Message}");
            return 1;
        }
    }
}
