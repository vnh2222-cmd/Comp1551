using FestivalManagement.Application.Services;
using FestivalManagement.Infrastructure.Configuration;
using FestivalManagement.Infrastructure.Data;
using FestivalManagement.Infrastructure.Export;
using FestivalManagement.Infrastructure.Repositories;
using FestivalManagement.WinForms.Configuration;
using FestivalManagement.WinForms.Controllers;
using FestivalManagement.WinForms.Views;

namespace FestivalManagement.WinForms;

internal static class Program
{
    /// <summary>
    /// Creates concrete dependencies and starts the Windows Forms message loop.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var appSettings = AppSettings.Load();
            var connectionFactory = new SqlServerConnectionFactory(
                new DatabaseOptions(appSettings.ConnectionString));

            var personRepository = new SqlServerPersonRepository(connectionFactory);
            var lookupRepository = new SqlServerLookupRepository(connectionFactory);
            var personService = new PersonService(personRepository, lookupRepository);
            var reportService = new ReportService(personRepository);
            var excelExporter = new ClosedXmlPersonExcelExporter();

            using var mainForm = new MainForm();
            var dialogService = new PersonEditorDialogService(personService);
            using var mainController = new MainController(
                mainForm,
                personService,
                reportService,
                dialogService,
                excelExporter);

            // Program.cs is the composition root: concrete classes are connected only here.
            System.Windows.Forms.Application.Run(mainForm);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"The application could not start. {exception.Message}",
                "Festival Management",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
