using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Autodesk.Revit.UI;

namespace GHD_APS_RevitTemplateAutomation;

public class App : IExternalApplication
{
    public Result OnStartup(UIControlledApplication application)
    {
        RegisterLibXlResolver();

        const string panelName = "GHD APS Template Automation";
        RibbonPanel panel = application.CreateRibbonPanel(panelName);

        string assemblyPath = Assembly.GetExecutingAssembly().Location;
        var buttonData = new PushButtonData(
            name: "HelloWorldButton",
            text: "Hello\nWorld",
            assemblyName: assemblyPath,
            className: "GHD_APS_RevitTemplateAutomation.Commands.HelloWorldCommand")
        {
            ToolTip = "Opens the GHD APS Revit Template Automation WPF MVVM test window."
        };

        panel.AddItem(buttonData);

        

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        return Result.Succeeded;
    }

    private static void RegisterLibXlResolver()
    {
        string addinDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
        NativeLibrary.SetDllImportResolver(typeof(libxl.Book).Assembly, (libraryName, assembly, searchPath) =>
        {
            if (libraryName.Equals("libxl", StringComparison.OrdinalIgnoreCase) ||
                libraryName.Equals("libxl.dll", StringComparison.OrdinalIgnoreCase))
            {
                string nativePath = Path.Combine(addinDir, "libxl.dll");
                if (File.Exists(nativePath))
                {
                    return NativeLibrary.Load(nativePath);
                }
            }
            return IntPtr.Zero;
        });
    }
}
