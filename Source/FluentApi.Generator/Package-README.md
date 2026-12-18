# Bars.Mvvm.FluentApi.Generator

This source code generator generates extension methods for Actipro's WPF Bars ViewModels to allow for method chaining to set properties in a more Fluent API style. 

# Features 
* Extension methods for fluent property assignment.
* Convenience methods to reduce boilerplate when building bar menus.

# Basic Usage

```csharp
// Method chaining to set properties.
new BarToggleButtonViewModel(key)
    .WithCommand(setTextAlignmentCommand, TextAlignment.Center)
    .WithKeyTipText("AC")
    .WithDescription("Center content with the page."));
```
Release Notes:

* 0.4.0
  * Added nullability annotation support as of Actipro 26.1.
  * Got rid of Scriban dependency
  * Removed the partial, untested Avalonia support. Only Actipro WPF Bars MVVM is supported.
  * Collection methods use proper singular names, such as `WithCategory` for `Categories` (previously `WithCategorie`).
  * Fixed generated code that did not compile for properties named after C# keywords or `Target`, collections named `Item`, collections whose singular name matches another property, command parameters that don't accept null, properties with protected or init setters, indexers and nested view models.
  * Methods for obsolete properties keep their documentation, and generated extension classes are documented.

* 0.3.2
  * Added extension methods for `RibbonViewModel.WithFirstTabSelected` and `RibbonViewModel.WithLastTabSelected`.

* 0.3.1
  * Extension methods marked as [Obsolete] will also be marked as obsolete. Projects treating obsolete warnings as errors will no longer fail, and consumer will be informed about the obsolete properties.

* 0.3.0
  * Renamed package to `Bars.Mvvm.FluentApi.Generator` to better reflect terminology, rather than `Bars.Mvvm.FluidApi.Generator`. No changes to functionality.
  * Continuing existing version history to maintain consistency with previous releases.


* 0.2.0
  * Added some minor tweaks to the WithFooter convenience method for InfoBar padding to be 0 rather than the default padding.
  * Extended the sample application and cleaned up some code related to another project that will be split into its own repository.


* 0.1.0 
  * Initial release with basic functionality for generating extension methods.
  * Convenience methods:
    * `WithCommand` to assign commands and parameters in a single call for ICommand properties with matching command parameter property.
    * `BarComboBox.WithUnmatchedTextCommand` with overload for setting IsUnmatchedTextAllowed.
    * `IHasVariantImages.WithImages` to set all image sizes for a `IHasVariantImages` using a registered image from `IBarImageProvider`.
    * `RibbonViewModel.WithFooter` with various overloads for quickly setting simple footer or info bar footer.
    * `WithItem`, `WithTab`, `WithGroup` for adding items to read-only `ObservableCollection<T>` properties on ViewModels like `RibbonTabViewModel.Groups`, `RibbonGroupViewModel.Items`, and `BarComboBoxViewModel.AboveMenuItems`.
    * `WithItems`, `WithTabs`, etc for adding a batch of items to `ObservableCollection<T>` properties.
    * `RibbonBackstageViewModel.WithItemSeparator` for adding a separator with top alignment, or provide parameter for bottom.