using UnityEngine;
using HarmonyLib;
using System.IO;
using Steamworks;
using System.Collections.Generic;
using System.Collections;
using System;
using System.Reflection;

namespace RavenM
{
    [HarmonyPatch(typeof(Destructible), "Die")]
    public class DestructibleDiePatch
    {
        /// <summary>
        /// The one that is dying because another player told us so. Everyone else already knows about it.
        /// </summary>
        private static Destructible dyingRemotely = null;

        private static readonly MethodInfo Die = typeof(Destructible).GetMethod("Die", BindingFlags.Instance | BindingFlags.NonPublic);

        public static void DieRemotely(Destructible destructible)
        {
            if (destructible == null || destructible.isDead)
                return;

            var previous = dyingRemotely;
            dyingRemotely = destructible;
            try
            {
                Die.Invoke(destructible, new object[] { new DamageInfo() });
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Failed to destroy {destructible.name}: {e}");
            }
            finally
            {
                dyingRemotely = previous;
            }
        }

        static void Prefix(Destructible __instance)
        {
            if (!IngameNetManager.instance.IsClient || __instance == dyingRemotely)
                return;

            var root = DestructiblePacket.Root(__instance);

            // Not registered, so nobody else knows about it.
            if (!root.TryGetComponent(out GuidComponent guid))
                return;

            var id = guid.guid;
            var index = Array.IndexOf(DestructiblePacket.GetDestructibles(root), __instance);

            if (index == -1)
                return;

            using MemoryStream memoryStream = new MemoryStream();
            var destroyPacket = new DestructibleDiePacket
            {
                Id = id,
                Index = index,
            };

            using (var writer = new ProtocolWriter(memoryStream))
            {
                writer.Write(destroyPacket);
            }

            byte[] data = memoryStream.ToArray();
            IngameNetManager.instance.SendPacketToServer(data, PacketType.DestroyDestructible, Constants.k_nSteamNetworkingSend_Reliable);

            Plugin.logger.LogDebug($"Destroy {__instance.name} id {id} idx {index}");
        }
    }

    public class DestructiblePacket
    {
        public int Id;

        public bool FullUpdate;

        // Only sent if FullUpdate.
        public int NameHash;

        // Only sent if FullUpdate.
        public ulong Mod;

        // Only sent if FullUpdate.
        public Vector3 Position;

        // Only sent if FullUpdate.
        public Quaternion Rotation;

        public BitArray States;

        public static GameObject Root(Destructible destructible)
        {
            return destructible.transform.root.gameObject;
        }

        public static Destructible[] GetDestructibles(GameObject root)
        {
            return DestructibleParts.Of(root).Parts;
        }
    }

    /// <summary>
    /// Remembers the destructibles of an object, both to not search for them all the time, and because
    /// we refer to them by index, which would change once a part breaks off.
    /// </summary>
    public class DestructibleParts : MonoBehaviour
    {
        [NonSerialized]
        public Destructible[] Parts;

        [NonSerialized]
        public bool IsVehicle;

        private bool[] sentStates;

        private Vector3 sentPosition;

        private Quaternion sentRotation;

        public static DestructibleParts Of(GameObject root)
        {
            if (!root.TryGetComponent(out DestructibleParts parts))
                parts = root.AddComponent<DestructibleParts>();

            // This is also the case for a copy of an object, which has parts of its own.
            if (parts.Parts == null)
            {
                parts.Parts = root.GetComponentsInChildren<Destructible>(includeInactive: true);
                parts.IsVehicle = root.TryGetComponent(out Vehicle _);
            }

            return parts;
        }

        /// <summary>
        /// Is there anything new since the last `TakeStates()`?
        /// </summary>
        public bool HasChanged()
        {
            if (sentStates == null)
                return true;

            for (int i = 0; i < Parts.Length; i++)
            {
                if (sentStates[i] != IsDead(i))
                    return true;
            }

            // The position of a vehicle has its own packet.
            return !IsVehicle && ((transform.position - sentPosition).sqrMagnitude > 0.0001f || Quaternion.Angle(transform.rotation, sentRotation) > 0.5f);
        }

        /// <summary>
        /// Which parts are dead, to be sent to the other players.
        /// </summary>
        public BitArray TakeStates()
        {
            sentStates ??= new bool[Parts.Length];
            sentPosition = transform.position;
            sentRotation = transform.rotation;

            for (int i = 0; i < Parts.Length; i++)
                sentStates[i] = IsDead(i);

            return new BitArray(sentStates);
        }

        private bool IsDead(int index)
        {
            return Parts[index] == null || Parts[index].isDead;
        }
    }

    public class BulkDestructiblePacket
    {
        public List<DestructiblePacket> Updates;
    }

    public class DestructibleDiePacket
    {
        public int Id;

        public int Index;
    }
}
