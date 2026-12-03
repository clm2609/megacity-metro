using Unity.Entities;
using Unity.Netcode;

namespace Unity.MegacityMetro.Gameplay
{
    public struct PlayerPlatform : IComponentData 
    {
        [GhostField] public int Value;
    }
}