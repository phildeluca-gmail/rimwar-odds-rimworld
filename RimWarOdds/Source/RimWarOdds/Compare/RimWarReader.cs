using System;
using System.Reflection;
using HarmonyLib;
using RimWorld.Planet;
using RimWarOdds.Core;

namespace RimWarOdds.Compare
{
    // Everything that touches Rim War lives here. Nothing else in the mod
    // knows it exists.
    //
    // Rim War's DLL is Torann's, sits in the workshop folder, and must not go
    // into lib\ - same rule as the game's own assemblies (CLAUDE.md 1). So
    // it's all reflection, and if a type doesn't resolve the mod goes quiet
    // instead of throwing.
    //
    // Shapes verified against v1.5/Assemblies/RimWar.dll on 2026-08-30:
    //   RimWar.Planet.WarObject : RimWorld.Planet.WorldObject
    //       int RimWarPoints, int PointDamage, int EffectivePoints   (properties)
    //   RimWar.Planet.RimWarSettlementComp : RimWorld.Planet.WorldObjectComp
    //       same three properties
    public static class RimWarReader
    {
        public static bool Available { get; private set; }

        private static bool resolved;

        private static Type warObjectType;
        private static Type settlementCompType;

        private static PropertyInfo warPoints;
        private static PropertyInfo warEffective;
        private static PropertyInfo compPoints;
        private static PropertyInfo compEffective;

        public static void Resolve()
        {
            if (resolved)
            {
                return;
            }
            resolved = true;

            warObjectType = AccessTools.TypeByName("RimWar.Planet.WarObject");
            settlementCompType = AccessTools.TypeByName("RimWar.Planet.RimWarSettlementComp");

            if (warObjectType == null && settlementCompType == null)
            {
                return;
            }

            if (warObjectType != null)
            {
                warPoints = AccessTools.Property(warObjectType, "RimWarPoints");
                warEffective = AccessTools.Property(warObjectType, "EffectivePoints");
            }

            if (settlementCompType != null)
            {
                compPoints = AccessTools.Property(settlementCompType, "RimWarPoints");
                compEffective = AccessTools.Property(settlementCompType, "EffectivePoints");
            }

            // a half-resolved Rim War is worse than none - better to sit out
            // than to print a number we got from one of two properties
            Available = (warPoints != null && warEffective != null)
                        || (compPoints != null && compEffective != null);

            if (!Available)
            {
                Logger.Warning("Rim War types found but the point properties didn't resolve. Version mismatch? Staying out of the way.");
            }
        }

        // null when this world object carries no Rim War data at all
        public static Reading? Read(WorldObject obj)
        {
            if (!Available || obj == null)
            {
                return null;
            }

            if (warObjectType != null && warObjectType.IsInstanceOfType(obj))
            {
                return new Reading(GetInt(warPoints, obj), GetInt(warEffective, obj), false);
            }

            if (settlementCompType != null)
            {
                var comp = obj.GetComponent(settlementCompType);
                if (comp != null)
                {
                    return new Reading(GetInt(compPoints, comp), GetInt(compEffective, comp), true);
                }
            }

            return null;
        }

        private static int GetInt(PropertyInfo prop, object target)
        {
            if (prop == null)
            {
                return 0;
            }

            try
            {
                return (int)prop.GetValue(target, null);
            }
            catch (Exception e)
            {
                // don't let another author's getter take down the world view
                Logger.Warning("Reading " + prop.Name + " threw: " + e.Message);
                return 0;
            }
        }

        public struct Reading
        {
            public readonly int Points;
            public readonly int Effective;

            // settlements are a spending budget, not a garrison - the label
            // has to say "can field", never "has". See architecture 3.
            public readonly bool IsSettlement;

            public Reading(int points, int effective, bool isSettlement)
            {
                Points = points;
                Effective = effective;
                IsSettlement = isSettlement;
            }
        }
    }
}
