namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// Interface for all template models that can render extension method code.
/// </summary>
internal interface IExtensionTemplateModel
{
    /// <summary>
    /// Renders the extension method code for this model.
    /// </summary>
    /// <returns>Source code for the extension method(s).</returns>
    string Render();
}
