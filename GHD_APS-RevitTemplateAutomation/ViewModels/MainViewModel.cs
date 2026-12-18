using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using GHD_APS_RevitTemplateAutomation.Helpers;

namespace GHD_APS_RevitTemplateAutomation.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly UIApplication _uiApp;
    private string _message = "Hello World!";

    public MainViewModel(UIApplication uiApp)
    {
        _uiApp = uiApp;
        RevitVersion = $"{_uiApp.Application.VersionName} ({_uiApp.Application.SubVersionNumber})";
        RunProgramCommand = new RelayCommand(_ => OnRunProgram());
        CloseCommand = new RelayCommand(_ => RequestClose?.Invoke());
    }

    public string Title => "GHD APS Revit Template Automation";

    public string RevitVersion { get; }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand RunProgramCommand { get; }
    public ICommand CloseCommand { get; }

    public event Action? RequestClose;

    private void OnRunProgram()
    {
        Document? doc = _uiApp.ActiveUIDocument?.Document;
        if (doc == null)
        {
            Message = "No open Revit document.";
            return;
        }

        try
        {
            APSHelpers.ExportToExcel(_uiApp.Application, doc, includeFireRating: true, includeComments: false);
            Message = $"Exported: {doc.Title}";
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }
}
