#!/usr/bin/env dotnet
#:project ../src/mynt.Vulkan/mynt.Vulkan.csproj
#:package piko.SDL3@0.0.6

using mynt;
using mynt.Vulkan;
using piko.SDL3;

Instance.MessageLogged += (severity, message) => Console.WriteLine($"[{severity}] {message}");

if (!SDL.Init(SDL.InitFlags.Video))
{
    Console.WriteLine($"Failed to initialize SDL: {SDL.GetError()}");
    return;
}

SDL.Window window = SDL.CreateWindow("Create Device Test", 800, 600, 0);
if (window.IsNull)
{
    Console.WriteLine($"Failed to create window: {SDL.GetError()}");
    return;
}

Instance instance = new VulkanInstance(new InstanceInfo());
Console.WriteLine(instance.Backend);

uint windowProps = SDL.GetWindowProperties(window);
nint metalView = 0;
SurfaceInfo surfaceInfo;
if (OperatingSystem.IsWindows())
{
    nint hinstance = SDL.GetPointerProperty(windowProps, SDL.Prop.WindowWin32InstancePointer, 0);
    nint hwnd = SDL.GetPointerProperty(windowProps, SDL.Prop.WindowWin32HwndPointer, 0);
    surfaceInfo = new SurfaceInfo(SurfaceType.Win32, hinstance, hwnd);
}
else if (OperatingSystem.IsLinux())
{
    string driver = SDL.GetCurrentVideoDriver();
    if (driver.Equals("wayland", StringComparison.InvariantCultureIgnoreCase))
    {
        nint display = SDL.GetPointerProperty(windowProps, SDL.Prop.WindowWaylandDisplayPointer, 0);
        nint wSurface = SDL.GetPointerProperty(windowProps, SDL.Prop.WindowWaylandSurfacePointer, 0);
        surfaceInfo = new SurfaceInfo(SurfaceType.Wayland, display, wSurface);
    }
    else if (driver.Equals("x11", StringComparison.InvariantCultureIgnoreCase))
    {
        nint display = SDL.GetPointerProperty(windowProps, SDL.Prop.WindowX11DisplayPointer, 0);
        long windowNum = SDL.GetNumberProperty(windowProps, SDL.Prop.WindowX11WindowNumber, 0);
        surfaceInfo = new SurfaceInfo(SurfaceType.Xcb, display, (nint) windowNum);
    }
    else
        throw new PlatformNotSupportedException($"Unsupported window manager \"{driver}\"!");
}
else if (OperatingSystem.IsMacOS())
{
    metalView = SDL.MetalCreateView(window);
    nint layer = SDL.MetalGetLayer(metalView);
    surfaceInfo = new SurfaceInfo(SurfaceType.Cocoa, 0, layer);
}
else
    throw new PlatformNotSupportedException("Unsupported OS!");

Surface surface = instance.CreateSurface(in surfaceInfo);
Device device = instance.CreateDevice(surface);

CommandList cl = device.CreateCommandList();
Swapchain swapchain = device.CreateSwapchain(new SwapchainInfo()
{
    Surface = surface,
    Format = Format.B8G8R8A8_UNorm,
    Size = new Size2D(1280, 720),
    PresentMode = PresentMode.Fifo,
    NumBuffers = 2
});

bool running = true;
while (running)
{
    while (SDL.PollEvent(out SDL.Event sdlEvent))
    {
        switch ((SDL.EventType) sdlEvent.Type)
        {
            case SDL.EventType.Quit:
                running = false;
                break;
        }
    }

    cl.Begin();
    cl.End();
    cl.Reset();
    //device.ExecuteCommandList(cl);
}

swapchain.Dispose();
cl.Dispose();

device.Dispose();
surface.Dispose();
instance.Dispose();
SDL.DestroyWindow(window);
SDL.Quit();