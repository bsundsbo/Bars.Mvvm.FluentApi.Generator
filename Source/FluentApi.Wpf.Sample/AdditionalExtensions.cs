using ActiproSoftware.Windows.Controls.Bars.Mvvm;
using MahApps.Metro.IconPacks;
using System.Windows.Media;

namespace Bars.Mvvm.FluentApi.Wpf.Sample;

public static class AdditionalExtensions
{
    /// <summary>
    /// Te
    /// </summary>
    /// <param name="_"></param>
    /// <param name="kind"></param>
    /// <returns></returns>
    public static ImageSource? CreateImage(this BarImageOptions _, PackIconMaterialKind kind)
    {
        return new MaterialImageExtension(kind)
            // ReSharper disable once NullableWarningSuppressionIsUsed
            .ProvideValue(null!) as ImageSource;
    }
}
