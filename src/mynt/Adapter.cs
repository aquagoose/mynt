namespace mynt;

public readonly record struct Adapter
{
    /// <summary>
    /// A handle to the underlying adapter. This value is backend specific, and should not be stored.
    /// </summary>
    public readonly nint Handle;
    
    /// <summary>
    /// The friendly name.
    /// </summary>
    public readonly string Name;

    /// <summary>
    /// The <see cref="AdapterType"/>.
    /// </summary>
    public readonly AdapterType Type;

    /// <summary>
    /// The size of the dedicated memory, in bytes.
    /// </summary>
    public readonly ulong DedicatedMemory;

    /// <summary>
    /// What extra features the adapter supports, and their limits.
    /// </summary>
    public readonly AdapterSupports Supports;

    public Adapter(IntPtr handle, string name, AdapterType type, ulong dedicatedMemory, AdapterSupports supports)
    {
        Handle = handle;
        Name = name;
        Type = type;
        DedicatedMemory = dedicatedMemory;
        Supports = supports;
    }

    public bool Equals(Adapter? other)
        => Handle == other?.Handle;
}