using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.EXT;
using Silk.NET.Vulkan.Extensions.KHR;

namespace mynt.Vulkan;

internal sealed unsafe class VulkanSurface : Surface
{
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    private readonly VkInstance _instance;
    
    public  readonly KhrSurface KhrSurface;
    public readonly SurfaceKHR Surface;
    
    public override SurfaceType Type { get; }
    
    public VulkanSurface(Vk vk, VkInstance instance, ref readonly SurfaceInfo info)
    {
        _vk = vk;
        _instance = instance;
        Type = info.Type;

        if (!_vk.TryGetInstanceExtension(_instance, out KhrSurface))
            throw new Exception("Failed to get Surface extension.");

        // yknow sometimes I wish C# had macros
        // I sure love copy-pasting the same code 5 times with only minor changes
        switch (info.Type)
        {
            case SurfaceType.Win32:
            {
                if (!_vk.TryGetInstanceExtension(_instance, out KhrWin32Surface ext))
                    throw new Exception("Failed to get Win32 surface extension.");
                
                Win32SurfaceCreateInfoKHR surfaceInfo = new()
                {
                    SType = StructureType.Win32SurfaceCreateInfoKhr,
                    Hinstance = info.Display,
                    Hwnd = info.Window
                };
                
                Instance.Log("Creating Win32 surface.");
                ext.CreateWin32Surface(_instance, &surfaceInfo, null, out Surface).Check("Create Win32 surface");
                ext.Dispose();
                break;
            }

            case SurfaceType.Wayland:
            {
                if (!_vk.TryGetInstanceExtension(_instance, out KhrWaylandSurface ext))
                    throw new Exception("Failed to get Wayland surface extension.");
                
                WaylandSurfaceCreateInfoKHR surfaceInfo = new()
                {
                    SType = StructureType.WaylandSurfaceCreateInfoKhr,
                    Display = (nint*) info.Display,
                    Surface = (nint*) info.Window
                };
                
                Instance.Log("Creating Wayland surface.");
                ext.CreateWaylandSurface(_instance, &surfaceInfo, null, out Surface).Check("Create Wayland surface");
                ext.Dispose();
                break;
            }

            case SurfaceType.Xcb:
            {
                if (!_vk.TryGetInstanceExtension(_instance, out KhrXcbSurface ext))
                    throw new Exception("Failed to get Xcb surface extension.");
                
                XcbSurfaceCreateInfoKHR surfaceInfo = new()
                {
                    SType = StructureType.XcbSurfaceCreateInfoKhr,
                    Connection = (nint*) info.Display,
                    Window = info.Window
                };
                
                Instance.Log("Creating Xcb surface.");
                ext.CreateXcbSurface(_instance, &surfaceInfo, null, out Surface).Check("Create Xcb surface");
                ext.Dispose();
                break;
            }

            case SurfaceType.Xlib:
            {
                if (!_vk.TryGetInstanceExtension(_instance, out KhrXlibSurface ext))
                    throw new Exception("Failed to get Xlib surface extension.");
                
                XlibSurfaceCreateInfoKHR surfaceInfo = new()
                {
                    SType = StructureType.XlibSurfaceCreateInfoKhr,
                    Dpy = (nint*) info.Display,
                    Window = info.Window
                };
                
                Instance.Log("Creating Xlib surface.");
                ext.CreateXlibSurface(_instance, &surfaceInfo, null, out Surface).Check("Create Xlib surface");
                ext.Dispose();
                break;
            }

            case SurfaceType.Cocoa:
            {
                if (!_vk.TryGetInstanceExtension(_instance, out ExtMetalSurface ext))
                    throw new Exception("Failed to get Metal surface extension.");
                
                MetalSurfaceCreateInfoEXT surfaceInfo = new()
                {
                    SType = StructureType.MetalSurfaceCreateInfoExt,
                    PLayer = (nint*) info.Window,
                };
                
                Instance.Log("Creating Metal surface.");
                ext.CreateMetalSurface(_instance, &surfaceInfo, null, out Surface).Check("Create Metal surface");
                ext.Dispose();
                break;
            }
            
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public override void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        
        Instance.Log("Destroying surface.");
        KhrSurface.DestroySurface(_instance, Surface, null);
        KhrSurface.Dispose();
    }
}