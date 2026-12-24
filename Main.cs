using BepInEx.Logging;
using HarmonyLib;
using Polytopia.Data;

namespace SpritualismRework;
public static class Main
{
    public static void Load(ManualLogSource logger)
    {
        logger.LogMessage("Here we go!");
        Harmony.CreateAndPatchAll(typeof(Main));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(TileData), nameof(TileData.GetMovementCost))]
    private static void TileData_GetMovementCost(ref int __result, TileData __instance, MapData map, TileData fromTile, PathFinderSettings settings)
    {
        if(settings.playerState == null || !settings.playerState.HasAbility(EnumCache<PlayerAbility.Type>.GetType("forestwalk"), settings.gameState))
            return;

        if (__result <= 10 || __instance.terrain != Polytopia.Data.TerrainData.Type.Forest)
            return;

        __instance.terrain = Polytopia.Data.TerrainData.Type.Field;
        try
        {
            __result = __instance.getMovementCostDefault(map, fromTile, settings);
        }
        finally
        {
            __instance.terrain = Polytopia.Data.TerrainData.Type.Forest;
        }
    }
}