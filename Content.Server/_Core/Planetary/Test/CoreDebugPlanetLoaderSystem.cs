#if DEBUG

using Content.Shared.GameTicking;
using Content.Shared.Teleportation.Components;
using Content.Shared.Teleportation.Systems;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Map.Components;
using Robust.Shared.Utility;

namespace Content.Server._Core.Planetary.Test;

/// <summary>
/// Debug builds only: when the Core debug map is loaded, loads the debug planet next to it
/// and links the two portal gates so you can walk between them.
/// </summary>
public sealed partial class CoreDebugPlanetLoaderSystem : EntitySystem
{
    [Dependency] private MapLoaderSystem _mapLoader = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private LinkedEntitySystem _linked = default!;

    private const string DebugToPlanetPortalProto = "PortalGateDebugToPlanet";
    private const string PlanetToDebugPortalProto = "PortalGatePlanetToDebug";

    private static readonly ResPath PlanetMapPath = new("/Maps/_Core/Test/core_dev_planet.yml");

    private bool _loaded;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RoundStartedEvent>(OnRoundStarted);
        SubscribeLocalEvent<RoundRestartCleanupEvent>(OnRoundRestartCleanup);
    }

    private void OnRoundStarted(RoundStartedEvent ev)
    {
        if (_loaded || FindPortal(DebugToPlanetPortalProto) is not { } debugPortal)
            return;

        if (!_mapLoader.TryLoadMap(PlanetMapPath, out var mapEntity, out _) || mapEntity is not { } map)
        {
            Log.Error($"Failed to load debug planet map {PlanetMapPath}");
            return;
        }

        var nullableMap = (map.Owner, (MapComponent?) map.Comp);
        _map.InitializeMap(nullableMap);
        _map.SetPaused(nullableMap, false);
        _loaded = true;

        if (FindPortal(PlanetToDebugPortalProto) is not { } planetPortal)
        {
            Log.Error($"Debug planet loaded, but {PlanetToDebugPortalProto} was not found");
            return;
        }

        _linked.OneWayLink(debugPortal, planetPortal);
        _linked.OneWayLink(planetPortal, debugPortal);

        SetupPortal(debugPortal);
        SetupPortal(planetPortal);

        Log.Info($"Loaded debug planet {PlanetMapPath} and linked {ToPrettyString(debugPortal)} <-> {ToPrettyString(planetPortal)}");
    }

    private void SetupPortal(EntityUid uid)
    {
        var portal = EnsureComp<PortalComponent>(uid);
        portal.CanTeleportToOtherMaps = true;
        portal.RandomTeleport = false;
        Dirty(uid, portal);
    }

    private EntityUid? FindPortal(string protoId)
    {
        var query = EntityQueryEnumerator<LinkedEntityComponent, MetaDataComponent>();
        while (query.MoveNext(out var uid, out _, out var meta))
        {
            if (meta.EntityPrototype?.ID == protoId)
                return uid;
        }

        return null;
    }

    private void OnRoundRestartCleanup(RoundRestartCleanupEvent ev)
    {
        _loaded = false;
    }
}

#endif
