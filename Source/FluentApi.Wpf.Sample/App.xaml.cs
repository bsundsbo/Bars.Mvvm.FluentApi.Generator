using ActiproSoftware.Licensing;
using System.Windows;

namespace Bars.Mvvm.FluentApi.Wpf.Sample;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    protected override void OnStartup(StartupEventArgs e)
    {
        string licensee = string.Empty;
        string licenseKey = string.Empty;
        ActiproLicenseManager.RegisterLicense(licensee, licenseKey);
        base.OnStartup(e);
    }
}

