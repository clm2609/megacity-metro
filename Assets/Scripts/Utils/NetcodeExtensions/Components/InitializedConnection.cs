using Unity.Entities;

namespace Unity.Netcode.Extensions
{
    // This component is used to mark connections as initialized to avoid
    // them being processed multiple times.
    public struct InitializedConnection : IComponentData { }
}