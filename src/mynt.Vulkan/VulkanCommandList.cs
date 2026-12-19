using System.Diagnostics;
using System.Runtime.InteropServices;
using Silk.NET.Vulkan;

namespace mynt.Vulkan;

internal sealed unsafe class VulkanCommandList : CommandList
{
    public override bool IsDisposed { get; protected set; }

    private readonly Vk _vk;
    private readonly VkDevice _device;
    private readonly CommandPool _pool;

    private readonly Queue<CommandBuffer> _availableCommandBuffers;
    private readonly Queue<Fence> _availableFences;
    private readonly List<SubmittedCommandBuffer> _submittedCommandBuffers;

    public CommandBuffer CurrentCommandBuffer;
    
    public VulkanCommandList(Vk vk, VkDevice device, uint queueFamilyIndex)
    {
        _vk = vk;
        _device = device;

        _availableCommandBuffers = [];
        _availableFences = [];
        _submittedCommandBuffers = [];

        CommandPoolCreateInfo poolInfo = new()
        {
            SType = StructureType.CommandPoolCreateInfo,
            QueueFamilyIndex = queueFamilyIndex,
            Flags = CommandPoolCreateFlags.ResetCommandBufferBit
        };

        Instance.Log("Creating command pool.");
        _vk.CreateCommandPool(_device, &poolInfo, null, out _pool).Check("Create command pool");
    }

    public override void Reset()
    {
        Debug.Assert(CurrentCommandBuffer.Handle != 0, "The command list has not been recorded to!");
        _vk.ResetCommandBuffer(CurrentCommandBuffer, CommandBufferResetFlags.None);
        _availableCommandBuffers.Enqueue(CurrentCommandBuffer);
        CurrentCommandBuffer = new CommandBuffer(); // we must reset the current command buffer otherwise it will trigger the asserts
    }

    public override void Begin(bool reusable = false)
    {
        Debug.Assert(CurrentCommandBuffer.Handle == 0,
            "The command list has already been recorded to! You must Execute the command list, or call Reset.");

        // acquires a command buffer, creating a new one if none are available in the queue.
        if (!_availableCommandBuffers.TryDequeue(out CurrentCommandBuffer))
        {
            CommandBufferAllocateInfo allocInfo = new()
            {
                SType = StructureType.CommandBufferAllocateInfo,
                CommandPool = _pool,
                CommandBufferCount = 1,
                Level = CommandBufferLevel.Primary
            };
            
            Instance.Log("Allocating new command buffer.");
            _vk.AllocateCommandBuffers(_device, &allocInfo, out CurrentCommandBuffer).Check("Allocate command buffer");
        }

        CommandBufferBeginInfo beginInfo = new()
        {
            SType = StructureType.CommandBufferAllocateInfo,
            Flags = reusable ? 0 : CommandBufferUsageFlags.OneTimeSubmitBit,
        };
        
        _vk.BeginCommandBuffer(CurrentCommandBuffer, &beginInfo);
    }
    
    public override void End()
    {
        Debug.Assert(CurrentCommandBuffer.Handle != 0, "The command list has not been recorded to!");
        _vk.EndCommandBuffer(CurrentCommandBuffer);
    }

    internal Fence RegisterSubmitted()
    {
        // loop through the submitted command buffers and add any that have completed back to the pool
        ReadOnlySpan<SubmittedCommandBuffer> submittedCbs = CollectionsMarshal.AsSpan(_submittedCommandBuffers);
        int submittedCbsLength = submittedCbs.Length;
        for (int i = 0; i < submittedCbsLength; i++)
        {
            ref readonly SubmittedCommandBuffer cb = ref submittedCbs[i];
            
            Result status = _vk.GetFenceStatus(_device, cb.Fence);
            if (status != Result.Success)
                continue;

            Fence f = cb.Fence;
            _vk.ResetFences(_device, 1, &f);
            _availableCommandBuffers.Enqueue(cb.Buffer);
            _availableFences.Enqueue(f);
            _submittedCommandBuffers.RemoveAt(i--);
            submittedCbsLength--;
        }
        
        if (!_availableFences.TryDequeue(out Fence fence))
        {
            FenceCreateInfo fenceInfo = new()
            {
                SType = StructureType.FenceCreateInfo
            };
            
            Instance.Log("Creating fence.");
            _vk.CreateFence(_device, &fenceInfo, null, out fence).Check("Create fence");
        }
        
        _submittedCommandBuffers.Add(new SubmittedCommandBuffer(CurrentCommandBuffer, fence));
        CurrentCommandBuffer = new CommandBuffer(); // we must reset the current command buffer otherwise it will trigger the asserts
        return fence;
    }

    public override void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        
        Instance.Log("Destroying command pool.");
        _vk.DestroyCommandPool(_device, _pool, null);
    }

    private readonly struct SubmittedCommandBuffer
    {
        public readonly CommandBuffer Buffer;
        public readonly Fence Fence;

        public SubmittedCommandBuffer(CommandBuffer buffer, Fence fence)
        {
            Buffer = buffer;
            Fence = fence;
        }
    }
}