namespace Bars.Mvvm.FluentApi.Generator.Extensions.Models;

/// <summary>
/// Represents a class used for generating code for setter for IHasVariantImages
/// </summary>
/// <param name="ClassName">Name of the class.</param>
internal record HasVariantImageTemplateModel(string ClassName) : IExtensionTemplateModel
{
    /// <inheritdoc />
    public string Render() => $$"""
            /// <summary>
            /// Sets image for <see cref="IHasVariantImages"/> looking up the images from <see cref="IBarImageProvider"/>
            /// using <see cref="{{ClassName}}.Key" />.
            /// </summary>
            /// <param name="target">The target to set the images on.</param>
            /// <param name="imageProvider">The image provider to get the image from.</param>
            public static {{ClassName}} WithImages(
                    this {{ClassName}} target,
                    IBarImageProvider imageProvider
                )
            {
                var hasVariantImages = target as IHasVariantImages;
                if (hasVariantImages != null)
                {
                    hasVariantImages.SmallImageSource = imageProvider.GetImageSource(target.Key!, BarImageSize.Small);
                    hasVariantImages.MediumImageSource = imageProvider.GetImageSource(target.Key!, BarImageSize.Medium);
                    hasVariantImages.LargeImageSource = imageProvider.GetImageSource(target.Key!, BarImageSize.Large);
                }

                return target;
            }
        """;
}
