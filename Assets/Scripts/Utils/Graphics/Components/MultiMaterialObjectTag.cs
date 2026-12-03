using Unity.Entities;


namespace Unity.MegacityMetro.Utils
{
    public struct MultiMaterialObjectTag : IComponentData
    {
    }

    public struct MultiMaterialUpdated : IComponentData
    {
    }
    
    [Unity.Netcode.GhostComponent(PrefabType = Unity.Netcode.GhostPrefabType.Client)]
    public struct SetPlayerColorTag : IComponentData
    {
    }
}
