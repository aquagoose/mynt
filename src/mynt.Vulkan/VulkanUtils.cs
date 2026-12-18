using System.Runtime.CompilerServices;
using Silk.NET.Core;
using Silk.NET.Vulkan;

namespace mynt.Vulkan;

internal static class VulkanUtils
{
    public static readonly Version32 ApiVersion = Vk.Version13;

    public static void Check(this Result result, string operation)
    {
        if (result != Result.Success)
            throw new Exception($"Vulkan operation \"{operation}\" failed: {result}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Version32 VersionToVK(Version version)
    {
        return Vk.MakeVersion((uint) version.Major, (uint) version.Minor, (uint) version.Build);
    }

    public static unsafe bool UnmanagedStringEqualsString(byte* str, string @string)
    {
        int i = 0;
        while (str[i] != 0)
        {
            if (i >= @string.Length || str[i] != @string[i++])
                return false;
        }

        return i == @string.Length;
    }
}