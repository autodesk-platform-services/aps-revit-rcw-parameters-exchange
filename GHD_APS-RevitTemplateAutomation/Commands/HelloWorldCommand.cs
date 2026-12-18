using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using GHD_APS_RevitTemplateAutomation.ViewModels;
using GHD_APS_RevitTemplateAutomation.Views;

namespace GHD_APS_RevitTemplateAutomation.Commands;

[Transaction(TransactionMode.Manual)]
public class HelloWorldCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        UIApplication uiApp = commandData.Application;

        var viewModel = new MainViewModel(uiApp);
        var window = new MainWindow
        {
            DataContext = viewModel
        };

        viewModel.RequestClose += () => window.Close();

        new WindowInteropHelper(window)
        {
            Owner = uiApp.MainWindowHandle
        };

        window.ShowDialog();
        return Result.Succeeded;
    }
}
