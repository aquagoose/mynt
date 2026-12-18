namespace mynt;

/// <summary>
/// Defines supported <see cref="Adapter"/> types.
/// </summary>
public enum AdapterType
{
    /// <summary>
    /// The type is not known.
    /// </summary>
    Unknown,
   
    /// <summary>
    /// A software adapter emulated by the CPU. Examples include llvmpipe.
    /// </summary>
    Software,
    
    /// <summary>
    /// An integrated GPU, such as one built into a CPU, or an APU. Examples include Intel UHD Graphics 620
    /// </summary>
    Integrated,
    
    /// <summary>
    /// A dedicated GPU, such as a dedicated graphics card. Examples include Nvidia RTX 6090 Super TI extreme edition
    /// </summary>
    Dedicated
}