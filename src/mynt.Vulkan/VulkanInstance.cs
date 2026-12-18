global using VkInstance = Silk.NET.Vulkan.Instance;
using System.Reflection;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;
using Silk.NET.Vulkan.Extensions.KHR;

namespace mynt.Vulkan;

public sealed unsafe class VulkanInstance : Instance
{
    /// <inheritdoc />
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    
    public readonly VkInstance Instance;

    /// <inheritdoc />
    public override Backend Backend => Backend.Vulkan;
    
    /// <summary>
    /// Create a new Vulkan <see cref="Instance"/>.
    /// </summary>
    /// <param name="info">The <see cref="InstanceInfo"/> describing the instance.</param>
    public VulkanInstance(in InstanceInfo info)
    {
        _vk = Vk.GetApi();
        
        AssemblyName? entryAssembly = Assembly.GetEntryAssembly()?.GetName();
        AssemblyName currentAssembly = Assembly.GetExecutingAssembly().GetName();

        string? appName = entryAssembly?.Name;
        const string myntName = "mynt";
        Version appVersion = entryAssembly?.Version ?? new Version(1, 0, 0);
        Version myntVersion = currentAssembly?.Version ?? new Version(1, 0, 0);

        nint pAppName = SilkMarshal.StringToPtr(appName);
        nint pMyntName = SilkMarshal.StringToPtr(myntName);

        ApplicationInfo appInfo = new()
        {
            SType = StructureType.ApplicationInfo,
            ApiVersion = VulkanUtils.ApiVersion,

            PApplicationName = (byte*) pAppName,
            ApplicationVersion = VulkanUtils.VersionToVK(appVersion),

            PEngineName = (byte*) pMyntName,
            EngineVersion = VulkanUtils.VersionToVK(myntVersion)
        };

        uint numExtensionProperties;
        _vk.EnumerateInstanceExtensionProperties((byte*) null, &numExtensionProperties, null);
        ExtensionProperties* extensionProperties = stackalloc ExtensionProperties[(int) numExtensionProperties];
        _vk.EnumerateInstanceExtensionProperties((byte*) null, &numExtensionProperties, extensionProperties);

        byte** instanceExtensions = stackalloc byte*[6];
        uint numInstanceExtensions = 0;
        
        for (uint i = 0; i < numExtensionProperties; i++)
        {
            byte* name = extensionProperties[i].ExtensionName;
            if (VulkanUtils.UnmanagedStringEqualsString(name, KhrSurface.ExtensionName) ||
                VulkanUtils.UnmanagedStringEqualsString(name, KhrWin32Surface.ExtensionName) ||
                VulkanUtils.UnmanagedStringEqualsString(name, KhrWaylandSurface.ExtensionName) ||
                VulkanUtils.UnmanagedStringEqualsString(name, KhrXcbSurface.ExtensionName) ||
                VulkanUtils.UnmanagedStringEqualsString(name, KhrXlibSurface.ExtensionName) ||
                VulkanUtils.UnmanagedStringEqualsString(name, ExtMetalSurface.ExtensionName))
            {
                instanceExtensions[numInstanceExtensions++] = name;
            }
        }

        InstanceCreateInfo instanceInfo = new()
        {
            SType = StructureType.InstanceCreateInfo,
            PApplicationInfo = &appInfo,

            EnabledExtensionCount = numInstanceExtensions,
            PpEnabledExtensionNames = instanceExtensions
        };

        Log("Creating instance.");
        _vk.CreateInstance(&instanceInfo, null, out Instance).Check("Create instance");
    }

    public override IReadOnlyList<Adapter> QueryAdapters()
    {
        uint numPhysicalDevices;
        _vk.EnumeratePhysicalDevices(Instance, &numPhysicalDevices, null);
        PhysicalDevice* physicalDevices = stackalloc PhysicalDevice[(int) numPhysicalDevices];
        _vk.EnumeratePhysicalDevices(Instance, &numPhysicalDevices, physicalDevices);

        List<Adapter> adapters = new List<Adapter>((int) numPhysicalDevices);
        for (uint i = 0; i < numPhysicalDevices; i++)
        {
            PhysicalDevice dev = physicalDevices[i];

            PhysicalDeviceProperties props;
            _vk.GetPhysicalDeviceProperties(dev, &props);
            
            if (props.ApiVersion < VulkanUtils.ApiVersion)
                continue;

            PhysicalDeviceMemoryProperties memoryProps;
            _vk.GetPhysicalDeviceMemoryProperties(dev, &memoryProps);

            nint handle = dev.Handle;
            string name = new string((sbyte*) props.DeviceName);

            AdapterType type = props.DeviceType switch
            {
                PhysicalDeviceType.Other => AdapterType.Unknown,
                PhysicalDeviceType.IntegratedGpu => AdapterType.Integrated,
                PhysicalDeviceType.DiscreteGpu => AdapterType.Dedicated,
                PhysicalDeviceType.VirtualGpu => AdapterType.Unknown,
                PhysicalDeviceType.Cpu => AdapterType.Software,
                _ => throw new ArgumentOutOfRangeException()
            };

            // i can't see a situation where the memory heap count will be less than 1, but worth accounting for.
            ulong dedicatedMemory = memoryProps.MemoryHeapCount > 0 ? memoryProps.MemoryHeaps[0].Size : 0;
            AdapterSupports supports = new AdapterSupports();

            adapters.Add(new Adapter(handle, name, type, dedicatedMemory, supports));
        }

        return adapters;
    }

    /// <inheritdoc />
    public override Surface CreateSurface(in SurfaceInfo info)
        => new VulkanSurface(_vk, Instance, in info);


    /// <inheritdoc />
    public override Device CreateDevice(Surface surface, Adapter? adapter = null)
    {
        PhysicalDevice physicalDevice;
        if (adapter is Adapter a)
            physicalDevice = new PhysicalDevice(a.Handle);
        else
        {
            IReadOnlyList<Adapter> adapters = QueryAdapters();
            if (adapters.Count == 0)
                throw new NotSupportedException("No supported adapters found!");
            physicalDevice = new PhysicalDevice(adapters[0].Handle);
        }

        return new VulkanDevice(_vk, Instance, physicalDevice, (VulkanSurface) surface);
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        
        Log("Destroying instance.");
        _vk.DestroyInstance(Instance, null);
        _vk.Dispose();
    }
}