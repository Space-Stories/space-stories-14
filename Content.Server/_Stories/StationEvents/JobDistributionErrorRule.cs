using Content.Server.Station.Components;
using Content.Server.Station.Systems;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;
using Content.Shared.Station.Components;
using Content.Shared.Station.Systems;
using Robust.Shared.Random;

namespace Content.Server._Stories.StationEvents;

public sealed partial class JobDistributionErrorRule : StationEventSystem<JobDistributionErrorRuleComponent>
{
    [Dependency] private ServerStationJobsSystem _stationJobs = default!;

    protected override void Started(EntityUid uid,
        JobDistributionErrorRuleComponent component,
        GameRuleComponent gameRule,
        GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!Station.TryGetRandomStation<StationEventEligibleComponent>(out var chosenStation, HasComp<StationJobsComponent>))
            return;

        var jobsAdded = RobustRandom.Next(component.MinJobs, component.MaxJobs);

        for (var i = 0; i < jobsAdded; i++)
        {
            var slotsAdded = RobustRandom.Next(component.MinAmount, component.MaxAmount);
            var chosenJob = RobustRandom.PickAndTake(component.Jobs);

            _stationJobs.TryAdjustJobSlot(chosenStation.Value, chosenJob, slotsAdded, true, true);
        }
    }
}
