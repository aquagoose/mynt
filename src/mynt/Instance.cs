using System.Runtime.CompilerServices;

namespace mynt;

/// <summary>
/// The base instance used to create <see cref="Device"/>s and enumerate <see cref="Adapter"/>s.
/// </summary>
public abstract class Instance : IDisposable
{
    public static event OnMessageLogged MessageLogged = delegate { };

    /// <summary>
    /// Gets if this <see cref="Instance"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }
    
    /// <summary>
    /// Gets the API <see cref="mynt.Backend"/> associated with this instance.
    /// </summary>
    public abstract Backend Backend { get; }

    /// <summary>
    /// Queries the supported <see cref="Adapter"/>s that can be used to create a <see cref="Device"/>.
    /// </summary>
    /// <returns>A list of supported <see cref="Adapter"/>s.</returns>
    public abstract IReadOnlyList<Adapter> QueryAdapters();

    /// <summary>
    /// Creates a <see cref="Surface"/>.
    /// </summary>
    /// <param name="info">The <see cref="SurfaceInfo"/> describing the surface.</param>
    /// <returns>The created <see cref="Surface"/>.</returns>
    public abstract Surface CreateSurface(in SurfaceInfo info);

    /// <summary>
    /// Create a <see cref="Device"/>/
    /// </summary>
    /// <param name="surface">The <see cref="Surface"/> to use during creation of the device.</param>
    /// <param name="adapter">An optional <see cref="Adapter"/> to associate the device with.
    /// If <see langword="null"/> provided, the first result of <see cref="QueryAdapters"/> will be used.</param>
    /// <returns>The created <see cref="Device"/>.</returns>
    public abstract Device CreateDevice(Surface surface, Adapter? adapter = null);
    
    /// <summary>
    /// Dispose of this <see cref="Instance"/>.
    /// </summary>
    public abstract void Dispose();

    /// <summary>
    /// Log a message.
    /// </summary>
    /// <param name="severity">The <see cref="LogSeverity"/> of the message.</param>
    /// <param name="message">The message to log.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Log(LogSeverity severity, string message)
        => MessageLogged(severity, message);

    /// <summary>
    /// Log a <see cref="LogSeverity.Verbose"/> message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Log(string message)
        => MessageLogged(LogSeverity.Verbose, message);

    public delegate void OnMessageLogged(LogSeverity severity, string message);
}