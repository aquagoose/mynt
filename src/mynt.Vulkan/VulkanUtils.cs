using System.Runtime.CompilerServices;
using Silk.NET.Core;
using Silk.NET.Vulkan;

namespace mynt.Vulkan;

internal static class VulkanUtils
{
    public static readonly Version32 ApiVersion = Vk.Version13;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Version32 VersionToVK(Version version)
    {
        return Vk.MakeVersion((uint) version.Major, (uint) version.Minor, (uint) version.Build);
    }
}