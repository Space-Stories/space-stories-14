using Content.Server.GameTicking;
using Content.Server.Station.Systems;
using Content.Shared._Stories.TargetingTeleporter;
using Content.Shared.GameTicking;
using Content.Shared.Station.Systems;
using Content.Shared.Whitelist;
using Robust.Shared.Random;

namespace Content.Server._Stories.TargetingTeleporter;

public sealed partial class TargetingTeleporterSystem : SharedTargetingTeleporterSystem
{
    [Dependency] private EntityWhitelistSystem _entityWhitelist = default!;
    [Dependency] private GameTicker _gameTicker = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private StationSystem _station = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<RoundStartedEvent>(OnRoundStarted);
        SubscribeLocalEvent<TargetingTeleporterComponent, ComponentInit>(OnInit);
    }

    private void OnInit(Entity<TargetingTeleporterComponent> entity, ref ComponentInit args)
    {
        if (_gameTicker.RunLevel == GameRunLevel.PreRoundLobby)
            return;

        var query = EntityQueryEnumerator<TargetingTeleporterComponent>();

        while (query.MoveNext(out var uid, out var component))
        {
            component.GridUid = GetEyeSpawnPoint((uid, component));
            Dirty((Entity<TargetingTeleporterComponent>)(uid, component));
        }
    }

    private void OnRoundStarted(RoundStartedEvent args)
    {
        var query = EntityQueryEnumerator<TargetingTeleporterComponent>();

        while (query.MoveNext(out var uid, out var component))
        {
            if (component.GridUid != null)
                continue;

            component.GridUid = GetEyeSpawnPoint((uid, component));
            Dirty((Entity<TargetingTeleporterComponent>)(uid, component));
        }
    }

    private EntityUid? GetEyeSpawnPoint(Entity<TargetingTeleporterComponent> entity)
    {
        var stations = _station.GetStationsSet();
        var neededStations = new HashSet<EntityUid>();

        foreach (var station in stations)
        {
            if (_entityWhitelist.IsWhitelistFail(entity.Comp.StationWhitelist, station))
                continue;

            if (_entityWhitelist.IsWhitelistPass(entity.Comp.StationBlacklist, station))
                continue;

            neededStations.Add(station);
        }

        var stationUid = _random.Pick(neededStations);
        var grid = _station.GetLargestGrid(stationUid);

        if (grid is { } gridUid)
            return gridUid;
        return null;
    }
}
