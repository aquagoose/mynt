global using VkDevice = Silk.NET.Vulkan.Device;
using System.Diagnostics;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace mynt.Vulkan;

internal sealed unsafe class VulkanDevice : Device
{
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    private readonly VkInstance _instance;

    public readonly PhysicalDevice PhysicalDevice;
    public readonly VkDevice Device;
    public readonly Queues Queues;
    
    public VulkanDevice(Vk vk, VkInstance instance, PhysicalDevice physicalDevice, VulkanSurface surface)
    {
        _vk = vk;
        _instance = instance;
        PhysicalDevice = physicalDevice;

        string[] extensions = [KhrSwapchain.ExtensionName];
        nint pExtensions = SilkMarshal.StringArrayToPtr(extensions);

        uint numQueueFamilies;
        _vk.GetPhysicalDeviceQueueFamilyProperties(PhysicalDevice, &numQueueFamilies, null);
        QueueFamilyProperties* queueFamilyProperties = stackalloc QueueFamilyProperties[(int) numQueueFamilies];
        _vk.GetPhysicalDeviceQueueFamilyProperties(PhysicalDevice, &numQueueFamilies, queueFamilyProperties);

        uint? graphicsFamily = null;
        uint? presentFamily = null;
        uint? computeFamily = null;
        for (uint i = 0; i < numQueueFamilies; i++)
        {
            if ((queueFamilyProperties[i].QueueFlags & QueueFlags.GraphicsBit) != 0)
                graphicsFamily = i;
            if ((queueFamilyProperties[i].QueueFlags & QueueFlags.ComputeBit) != 0)
                computeFamily = i;
            surface.KhrSurface.GetPhysicalDeviceSurfaceSupport(physicalDevice, i, surface.Surface, out Bool32 supported);
            if (supported)
                presentFamily = i;

            if (graphicsFamily.HasValue && presentFamily.HasValue && computeFamily.HasValue)
                break;
        }

        if (!graphicsFamily.HasValue || !presentFamily.HasValue || !computeFamily.HasValue)
        {
            throw new NotSupportedException(
                $"One or more required queues missing! Queues present: Graphics: {graphicsFamily.HasValue}, Present: {presentFamily.HasValue}, Compute: {computeFamily.HasValue}");
        }

        Queues.GraphicsIndex = graphicsFamily.Value;
        Queues.PresentIndex = presentFamily.Value;
        Queues.ComputeIndex = computeFamily.Value;

        HashSet<uint> uniqueQueueFamilies = Queues.UniqueQueues;
        DeviceQueueCreateInfo* queueInfos = stackalloc DeviceQueueCreateInfo[uniqueQueueFamilies.Count];

        uint queueIndex = 0;
        float priority = 1.0f;
        foreach (uint queue in uniqueQueueFamilies)
        {
            queueInfos[queueIndex++] = new DeviceQueueCreateInfo
            {
                SType = StructureType.DeviceQueueCreateInfo,
                QueueCount = 1,
                QueueFamilyIndex = queue,
                PQueuePriorities = &priority
            };
        }

        PhysicalDeviceFeatures features = new PhysicalDeviceFeatures();
        
        DeviceCreateInfo deviceInfo = new()
        {
            SType = StructureType.DeviceCreateInfo,

            EnabledExtensionCount = (uint) extensions.Length,
            PpEnabledExtensionNames = (byte**) pExtensions,
            
            QueueCreateInfoCount = queueIndex, // the index happens to double as a length
            PQueueCreateInfos = queueInfos,
            
            PEnabledFeatures = &features,
        };

        Instance.Log("Creating device.");
        _vk.CreateDevice(PhysicalDevice, &deviceInfo, null, out Device).Check("Create device");
        
        Instance.Log("Getting queues.");
        _vk.GetDeviceQueue(Device, Queues.GraphicsIndex, 0, out Queues.Graphics);
        _vk.GetDeviceQueue(Device, Queues.PresentIndex, 0, out Queues.Present);
        _vk.GetDeviceQueue(Device, Queues.ComputeIndex, 0, out Queues.Compute);
    }

    public override CommandList CreateCommandList()
        => new VulkanCommandList(_vk, Device, Queues.GraphicsIndex);

    public override Swapchain CreateSwapchain(in SwapchainInfo info)
        => new VulkanSwapchain(_vk, _instance, PhysicalDevice, Device, in Queues, in info);

    public override void ExecuteCommandList(CommandList cl)
    {
        VulkanCommandList vulkanCl = (VulkanCommandList) cl;
        CommandBuffer cb = vulkanCl.CurrentCommandBuffer;
        
        Debug.Assert(cb.Handle != 0, "The command list has not been recorded to!");
        Fence fence = vulkanCl.RegisterSubmitted();

        SubmitInfo submitInfo = new()
        {
            SType = StructureType.SubmitInfo,

            CommandBufferCount = 1,
            PCommandBuffers = &cb
        };

        _vk.QueueSubmit(Queues.Graphics, 1, &submitInfo, fence).Check("Submit queue");
    }

    public override void Dispose()
    {
        Instance.Log("Destroying device.");
        _vk.DestroyDevice(Device, null);
    }
}