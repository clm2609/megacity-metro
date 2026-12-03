using Unity.Entities;

namespace Unity.Netcode.Extensions
{
    public struct EnableConnectionMonitor : IComponentData
    {
    }
    
    public struct ConnectionStateInfoRequest : Unity.Netcode.IRpcCommand
    {
        public int ReasonID;
        public int State;
    }
}