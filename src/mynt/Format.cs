namespace mynt;

/// <summary>
/// Represents supported pixel (and other) formats.
/// </summary>
/// <remarks>Based on DXGI_FORMAT.</remarks>
public enum Format
{
    Unknown,
    
    // 8 bits
    R8_UNorm,
    R8_UInt,
    R8_SNorm,
    R8_SInt,
    A8_UNorm,
    
    // 16 bits
    R8G8_UNorm,
    R8G8_UInt,
    R8G8_SNorm,
    R8G8_SInt,
    R16_Float,
    D16_UNorm,
    R16_UNorm,
    R16_UInt,
    R16_SNorm,
    R16_SInt,
    B5G6R5_UNorm,
    B5G5R5A1_UNorm,
    R10G10B10A2_UNorm,
    R10G10B10A2_UInt,
    R11G11B10_Float,
    
    // 32 bits
    R8G8B8A8_UNorm,
    R8G8B8A8_UNorm_SRGB,
    R8G8B8A8_UInt,
    R8G8B8A8_SNorm,
    R8G8B8A8_SInt,
    B8G8R8A8_UNorm,
    B8G8R8A8_UNorm_SRGB,
    R16G16_Float,
    R16G16_UNorm,
    R16G16_UInt,
    R16G16_SNorm,
    R16G16_SInt,
    R32_Float,
    R32_UInt,
    R32_SInt,
    
    // 64 bits
    R16G16B16A16_Float,
    R16G16B16A16_UNorm,
    R16G16B16A16_UInt,
    R16G16B16A16_SNorm,
    R16G16B16A16_SInt,
    R32G32_Float,
    R32G32_UInt,
    R32G32_SInt,

    // 96 bits
    R32G32B32_Float,
    R32G32B32_UInt,
    R32G32B32_SInt,
    
    // 128 bits
    R32G32B32A32_Float,
    R32G32B32A32_UInt,
    R32G32B32A32_SInt,

    // Depth
    D24_UNorm_S8_UInt,
    D32_Float,

    // Compressed
    BC1_UNorm,
    BC1_UNorm_SRGB,
    BC2_UNorm,
    BC2_UNorm_SRGB,
    BC3_UNorm,
    BC3_UNorm_SRGB,
    BC4_UNorm,
    BC4_SNorm,
    BC5_UNorm,
    BC5_SNorm,
    BC6H_UF16,
    BC6H_SF16,
    BC7_UNorm,
    BC7_UNorm_SRGB,
}