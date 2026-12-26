using System;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Decisions;

namespace FrogBattleV4.UI;

public class Decider : IDecisionProvider
{
    private readonly TaskCompletionSource<TurnDecision> _selectionTcs = new();

    public event EventHandler<PlayerDecisionRequest>? Deciding;

    /// <summary>
    /// Gets the current player selection request being awaited by the battle manager.
    /// </summary>
    public PlayerDecisionRequest? CurrentRequest { get; private set; }

    /// <summary>
    /// Resolves the currently waiting decision request.
    /// </summary>
    /// <param name="decision">The decision. Can be a consumable or shard link decision.</param>
    public void Decide(TurnDecision decision)
    {
        _selectionTcs.SetResult(decision);
    }

    public Task<TurnDecision> GetSelectionAsync(PlayerDecisionRequest request, CancellationToken cancellationToken)
    {
        OnDeciding(request);
        return _selectionTcs.Task;
    }

    protected virtual void OnDeciding(PlayerDecisionRequest e)
    {
        CurrentRequest = e;
        Deciding?.Invoke(this, e);
    }
}