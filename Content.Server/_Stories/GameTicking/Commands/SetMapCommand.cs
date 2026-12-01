using System.Linq;
using Content.Server.Administration;
using Content.Server.GameTicking;
using Content.Server.Maps;
using Content.Shared.Administration;
using Content.Shared.CCVar;
using Content.Shared.Maps;
using Robust.Shared.Configuration;
using Robust.Shared.Console;
using Robust.Shared.Prototypes;

namespace Content.Server._Stories.GameTicking.Commands;

[AdminCommand(AdminFlags.Round)]
internal sealed partial class SetMapCommand : IConsoleCommand
{
    [Dependency] private IConfigurationManager _configurationManager = default!;
    [Dependency] private IEntityManager _entityManager = default!;
    [Dependency] private IGameMapManager _gameMapManager = default!;

    public string Command => "setmap";
    public string Description => Loc.GetString("setmap-command-description");
    public string Help => Loc.GetString("setmap-command-help");

    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length != 1)
        {
            shell.WriteLine(Loc.GetString("setmap-command-need-one-argument"));
            return;
        }

        var name = args[0];

        var ticker = _entityManager.EntitySysManager.GetEntitySystem<ServerGameTicker>();
        if (ticker.CanUpdateMap())
        {
            _configurationManager.SetCVar(CCVars.GameMap, "");

            _gameMapManager.SelectMap(name);
            ticker.UpdateInfoText();
            shell.WriteLine(Loc.GetString("setmap-command-success", ("map", name)));
        }
        else
        {
            ticker.Log.Debug("Ticker cannot update map");
            shell.WriteLine(Loc.GetString("setmap-command-failed", ("map", name)));
        }
    }

    public CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        if (args.Length == 1)
        {
            var options = IoCManager.Resolve<IPrototypeManager>()
                .EnumeratePrototypes<GameMapPrototype>()
                .Select(p => new CompletionOption(p.ID, p.MapName))
                .OrderBy(p => p.Value);

            return CompletionResult.FromHintOptions(options, Loc.GetString("setmap-command-arg-map"));
        }

        return CompletionResult.Empty;
    }
}
