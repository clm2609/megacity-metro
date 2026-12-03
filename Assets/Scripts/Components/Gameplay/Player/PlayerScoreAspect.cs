using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.Netcode.Extensions;

namespace Unity.MegacityMetro.Gameplay
{
    /// <summary>
    /// Player score snapshot (plain struct; replaces the removed IAspect)
    /// </summary>
    public struct PlayerScoreAspect
    {
        public Entity Self;
        public int Platform;
        public int Kills;
        public FixedString64Bytes Name;
        public int Value;
        public int NetworkId;
        public FixedString64Bytes Killed;
        public bool IsOwnerPlayer;

        public static PlayerScoreAspect Create(Entity self, in PlayerScore score, in PlayerPlatform platform,
            in PlayerName name, in GhostOwner ghostOwner)
        {
            return new PlayerScoreAspect
            {
                Self = self,
                Platform = platform.Value,
                Kills = score.Kills,
                Name = name.Name,
                Value = (int)math.trunc(score.Value / 10f),
                NetworkId = ghostOwner.NetworkId,
                Killed = score.KilledPlayer,
                IsOwnerPlayer = score.IsLocalPlayer,
            };
        }
    }
}
