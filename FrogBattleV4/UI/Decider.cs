using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core;
using FrogBattleV4.Core.Abilities;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Decisions;
using FrorgWork;
using FrorgWork.Graphics;

namespace FrogBattleV4.UI;

public class Decider(FrorgGameBase game) : IDecisionProvider
{
    public async Task<TurnDecision> GetSelectionAsync(PlayerDecisionRequest request, CancellationToken cancellationToken)
    {
        var enemies = request.Environment.GetEnemies(request.User).ToArray();
        var shards = request.Environment.GetShards(request.User).ToArray();
        var shardMenu = new RectangularMenu<ShardId>(game, shards.Length, 1, shards);
        var targetMenu = new RectangularMenu<EntityUid>(game, 1, enemies.Length, enemies);
        return new ShardLinkDecision(await shardMenu.WaitAllSelections(), await targetMenu.WaitNextSelection());
    }
}