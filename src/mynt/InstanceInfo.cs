namespace mynt;

/// <summary>
/// Describes an <see cref="Instance"/>.
/// </summary>
public struct InstanceInfo
{
    /// <summary>
    /// The API <see cref="mynt.Backend"/> to use.
    /// </summary>
    public Backend Backend;

    /// <summary>
    /// Enable debugging.
    /// </summary>
    public bool Debug;
}