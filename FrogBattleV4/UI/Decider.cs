using System;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Decisions;

namespace FrogBattleV4.UI;

public class Decider : IDecisionProvider
{
    public event EventHandler<PlayerDecisionRequest>? Deciding;
    public TaskCompletionSource<TurnDecision> SelectionTcs { get; private set; } = new();

    public Task<TurnDecision> GetSelectionAsync(PlayerDecisionRequest request, CancellationToken cancellationToken)
    {
        OnDeciding(request);
        return SelectionTcs.Task;
    }

    protected virtual void OnDeciding(PlayerDecisionRequest e)
    {
        Deciding?.Invoke(this, e);
    }
}