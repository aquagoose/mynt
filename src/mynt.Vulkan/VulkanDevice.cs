global using VkDevice = Silk.NET.Vulkan.Device;
using Silk.NET.Vulkan;

namespace mynt.Vulkan;

internal sealed class VulkanDevice : Device
{
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    private readonly VkInstance _instance;

    public readonly PhysicalDevice PhysicalDevice;
    public readonly VkDevice Device;
    
    public VulkanDevice(Vk vk, VkInstance instance, PhysicalDevice physicalDevice, VulkanSurface surface)
    {
        _vk = vk;
        _instance = instance;
        PhysicalDevice = physicalDevice;
    }
    
    public override void Dispose()
    {
        throw new NotImplementedException();
    }
}