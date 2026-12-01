using Content.Server.Polymorph.Systems;
using Content.Shared.EntityEffects;
using Content.Shared.EntityEffects.Effects;

namespace Content.Server.EntityEffects.Effects;

public sealed partial class RevertEntityEffectSystem : EntityEffectSystem<MetaDataComponent, Revert>
{
    [Dependency] private PolymorphSystem _polymorph = default!;

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<Revert> args)
    {
        _polymorph.Revert(entity.Owner);
    }
}
