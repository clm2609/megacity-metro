using Unity.Collections;
using Unity.Entities;

namespace Unity.Netcode.Extensions
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation, WorldSystemFilterFlags.ServerSimulation)]
    public partial struct ConnectionMonitorSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<EnableConnectionMonitor>();
        }

        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            foreach (var (_, entity) in SystemAPI
                         .Query<RefRO<Unity.Netcode.NetworkStreamConnection>>()
                         .WithNone<Unity.Netcode.ConnectionState>()
                         .WithEntityAccess())
            {
                ecb.AddComponent<Unity.Netcode.ConnectionState>(entity);
            }
            
            foreach (var (networkId, entity) in SystemAPI
                         .Query<RefRO<Unity.Netcode.NetworkId>>()
                         .WithNone<InitializedConnection>()
                         .WithEntityAccess())
            {
                var connectionInfoRequest = new ConnectionStateInfoRequest
                {
                    State = (int)Unity.Netcode.ConnectionState.State.Connected,
                };
                var requestEntity = ecb.CreateEntity();
                ecb.AddComponent<Unity.Netcode.SendRpcCommandRequest>(requestEntity);
                ecb.AddComponent(requestEntity, connectionInfoRequest);
                ecb.AddComponent(entity, new InitializedConnection());
                UnityEngine.Debug.Log($"[Server] New connection ID:{networkId.ValueRO.Value}");
            }
            
            foreach (var (connectionState, entity) in SystemAPI
                         .Query<RefRO<Unity.Netcode.ConnectionState>>()
                         .WithNone<Unity.Netcode.NetworkStreamConnection>()
                         .WithEntityAccess())
            {
                var id = connectionState.ValueRO.NetworkId;
                var reasonId = (int)connectionState.ValueRO.DisconnectReason;
                var reason = connectionState.ValueRO.DisconnectReason.ToFixedString();
                var disconnectedSuccessInfoRequest = new ConnectionStateInfoRequest
                {
                    ReasonID = reasonId,
                    State = (int)Unity.Netcode.ConnectionState.State.Disconnected,
                };
                var requestEntity = ecb.CreateEntity();
                ecb.AddComponent<Unity.Netcode.SendRpcCommandRequest>(requestEntity);
                ecb.AddComponent(requestEntity, disconnectedSuccessInfoRequest);
                ecb.RemoveComponent<Unity.Netcode.ConnectionState>(entity);
                UnityEngine.Debug.Log($"[Server] Connection disconnected ID:{id} Reason:{reason}");
            }
            ecb.Playback(state.EntityManager);
        }
    }
}