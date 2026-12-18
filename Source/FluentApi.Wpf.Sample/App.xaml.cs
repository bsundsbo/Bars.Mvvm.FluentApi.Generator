using ActiproSoftware.Licensing;
using Microsoft.Extensions.Configuration;
using System.Windows;

namespace Bars.Mvvm.FluentApi.Wpf.Sample;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    protected override void OnStartup(StartupEventArgs e)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<App>(optional: true)
            .Build();

        string? licensee = configuration["Actipro:Licensee"];
        string? licenseKey = configuration["Actipro:LicenseKey"];
        if (!string.IsNullOrWhiteSpace(licenseKey) && !string.IsNullOrWhiteSpace(licensee))
        {
            ActiproLicenseManager.RegisterLicense(licensee, licenseKey);
        }

        base.OnStartup(e);
    }
}

