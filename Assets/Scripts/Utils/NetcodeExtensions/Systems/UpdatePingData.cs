using Unity.Burst;
using Unity.Entities;

namespace Unity.Netcode.Extensions
{
    [UpdateAfter(typeof(UpdateFPSData))]
    [UpdateInGroup(typeof(NetCodePanelStats))]
    public partial struct UpdatePingData : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PlayerStats>();
        }
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var playerStats = SystemAPI.GetSingletonRW<PlayerStats>().ValueRW;
            if (!playerStats.ShouldUpdate)
                return;

            foreach (var (networkId, networkSnapshotAck) in SystemAPI.Query<RefRO<Unity.Netcode.NetworkId>, RefRO<Unity.Netcode.NetworkSnapshotAck>>())
            {
                if (playerStats.NetworkId == networkId.ValueRO.Value)
                {
                    playerStats.EstimatedRTT = (int)networkSnapshotAck.ValueRO.EstimatedRTT;
                    playerStats.DeviationRTT = (int)networkSnapshotAck.ValueRO.DeviationRTT;
                }
            }
            SystemAPI.SetSingleton(playerStats);
        }
    }
}