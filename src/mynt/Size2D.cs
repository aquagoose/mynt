namespace mynt;

/// <summary>
/// A 2-dimensional size with a width and height.
/// </summary>
public record struct Size2D
{
    /// <summary>
    /// The width.
    /// </summary>
    public uint Width;

    /// <summary>
    /// The height.
    /// </summary>
    public uint Height;

    /// <summary>
    /// Constructs a size from a width and height.
    /// </summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public Size2D(uint width, uint height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Constructs a size from a scalar value.
    /// </summary>
    /// <param name="wh">The scalar value to apply </param>
    public Size2D(uint wh)
    {
        Width = wh;
        Height = wh;
    }

    public override string ToString()
    {
        return $"{Width}x{Height}";
    }
}