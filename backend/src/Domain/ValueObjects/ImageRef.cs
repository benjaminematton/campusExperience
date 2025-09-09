namespace CampusExperiences.Domain.ValueObjects;

public record ImageRef
{
    public string Url { get; }
    public string? AltText { get; }
    public int? Width { get; }
    public int? Height { get; }

    private ImageRef(string url, string? altText, int? width, int? height)
    {
        Url = url;
        AltText = altText;
        Width = width;
        Height = height;
    }

    public static ImageRef Create(string url, string? altText = null, int? width = null, int? height = null)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or empty", nameof(url));

        if (!Uri.TryCreate(url, UriKind.Absolute, out _))
            throw new ArgumentException("URL must be a valid absolute URI", nameof(url));

        if (width.HasValue && width <= 0)
            throw new ArgumentException("Width must be positive", nameof(width));

        if (height.HasValue && height <= 0)
            throw new ArgumentException("Height must be positive", nameof(height));

        return new ImageRef(url, altText, width, height);
    }

    public override string ToString()
    {
        return Url;
    }
}
