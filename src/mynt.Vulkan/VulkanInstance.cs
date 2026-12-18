using System.Reflection;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;

namespace mynt.Vulkan;

public sealed unsafe class VulkanInstance : Instance
{
    /// <inheritdoc />
    public override bool IsDisposed { get; protected set; }

    /// <summary>
    /// Create a new Vulkan <see cref="Instance"/>.
    /// </summary>
    /// <param name="info">The <see cref="InstanceInfo"/> describing the instance.</param>
    public VulkanInstance(in InstanceInfo info)
    {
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
        
        
    }

    /// <inheritdoc />
    public override void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
    }
}