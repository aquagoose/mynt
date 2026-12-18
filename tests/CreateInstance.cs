#!/usr/bin/env dotnet
#:project ../src/mynt.Vulkan/mynt.Vulkan.csproj

using mynt;
using mynt.Vulkan;

Instance.MessageLogged += (severity, message) => Console.WriteLine($"[{severity}] {message}");

Instance instance = new VulkanInstance(new InstanceInfo());
Console.WriteLine(instance.Backend);

foreach (Adapter adapter in instance.QueryAdapters())
    Console.WriteLine(adapter);

instance.Dispose();