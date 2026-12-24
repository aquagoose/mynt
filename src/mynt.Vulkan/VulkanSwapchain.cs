using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace mynt.Vulkan;

internal sealed unsafe class VulkanSwapchain : Swapchain
{
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    private readonly PhysicalDevice _physicalDevice;
    private readonly VkDevice _device;
    private readonly Queue _presentQueue;

    private readonly VulkanSurface _surface;
    private readonly uint _numBuffers;
    private readonly Format _format;
    private Size2D _size;
    private PresentMode _presentMode;

    private readonly KhrSwapchain _khrSwapchain;
    private SwapchainKHR _swapchain;
    
    public VulkanSwapchain(Vk vk, VkInstance instance, PhysicalDevice physicalDevice, VkDevice device,
        ref readonly Queues queues, ref readonly SwapchainInfo info)
    {
        _vk = vk;
        _physicalDevice = physicalDevice;
        _device = device;
        _presentQueue = queues.Present;

        _surface = (VulkanSurface) info.Surface;
        _numBuffers = info.NumBuffers;
        _format = info.Format;
        _size = info.Size;
        _presentMode = info.PresentMode;

        if (queues.GraphicsIndex != queues.PresentIndex)
            throw new NotImplementedException("The graphics and present queues must currently be the same queue!");

        if (!_vk.TryGetDeviceExtension(instance, _device, out _khrSwapchain))
            throw new Exception("Failed to get KhrSwapchain device extension.");
        
        RecreateSwapchain();
    }
    
    public override void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        
        _khrSwapchain.DestroySwapchain(_device, _swapchain, null);
        _khrSwapchain.Dispose();
    }

    private void RecreateSwapchain()
    {
        KhrSurface khrSurface = _surface.KhrSurface;
        SurfaceCapabilitiesKHR surfaceCapabilities;
        khrSurface.GetPhysicalDeviceSurfaceCapabilities(_physicalDevice, _surface.Surface, &surfaceCapabilities);
        
        Instance.Log($"Requesting size {_size}");
        Extent2D extent = new Extent2D(_size.Width, _size.Height);
        extent.Width = uint.Clamp(extent.Width, surfaceCapabilities.MinImageExtent.Width, surfaceCapabilities.MaxImageExtent.Height);
        extent.Height = uint.Clamp(extent.Height, surfaceCapabilities.MinImageExtent.Height, surfaceCapabilities.MinImageExtent.Height);
        Instance.Log($"Using size {extent.Width}x{extent.Height}");
        
        Instance.Log($"Requesting format {_format}.");
        VkFormat format = _format.ToVk();
        
        uint numSurfaceFormats;
        khrSurface.GetPhysicalDeviceSurfaceFormats(_physicalDevice, _surface.Surface, &numSurfaceFormats, null);
        SurfaceFormatKHR* surfaceFormats = stackalloc SurfaceFormatKHR[(int) numSurfaceFormats];
        khrSurface.GetPhysicalDeviceSurfaceFormats(_physicalDevice, _surface.Surface, &numSurfaceFormats, surfaceFormats);

        for (uint i = 0; i < numSurfaceFormats; i++)
        {
            if (surfaceFormats[i].Format == format)
                goto FORMAT_FOUND;
        }

        throw new NotSupportedException($"The requested format {_format} is not supported!");
        
        FORMAT_FOUND:
        
        Instance.Log($"Requesting {_numBuffers} buffers.");
        uint numBuffers = uint.Clamp(_numBuffers, surfaceCapabilities.MinImageCount, surfaceCapabilities.MaxImageCount);
        Instance.Log($"Using {numBuffers} buffers.");
        
        Instance.Log($"Requesting present mode {_presentMode}");
        PresentModeKHR presentMode = _presentMode switch
        {
            PresentMode.Fifo => PresentModeKHR.FifoKhr,
            PresentMode.Immediate => PresentModeKHR.ImmediateKhr,
            PresentMode.Mailbox => PresentModeKHR.MailboxKhr,
            _ => throw new ArgumentOutOfRangeException()
        };
        
        SwapchainKHR oldSwapchain = _swapchain;
        SwapchainCreateInfoKHR swapchainInfo = new()
        {
            SType = StructureType.SwapchainCreateInfoKhr,
            Surface = _surface.Surface,
            
            ImageExtent = extent,
            ImageFormat = format,
            ImageColorSpace = ColorSpaceKHR.SpaceSrgbNonlinearKhr,
            ImageArrayLayers = 1,
            ImageUsage = ImageUsageFlags.ColorAttachmentBit,
            MinImageCount = numBuffers,
            
            PresentMode = presentMode,
            Clipped = false,
            ImageSharingMode = SharingMode.Exclusive,
            CompositeAlpha = CompositeAlphaFlagsKHR.OpaqueBitKhr,
            PreTransform = SurfaceTransformFlagsKHR.IdentityBitKhr,
            
            OldSwapchain = oldSwapchain
        };

        Instance.Log("Creating swapchain.");
        _khrSwapchain.CreateSwapchain(_device, &swapchainInfo, null, out _swapchain).Check("Create swapchain");

        // if the old swapchain is valid, we must only destroy it once the new swapchain has been created.
        if (oldSwapchain.Handle != 0)
            _khrSwapchain.DestroySwapchain(_device, oldSwapchain, null);
    }
}