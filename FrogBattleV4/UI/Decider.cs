using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using FrogBattleV4.Core.Combat;
using FrogBattleV4.Core.Decisions;

namespace FrogBattleV4.UI;

public class Decider : IDecisionProvider
{
    [AllowNull] private TaskCompletionSource<TurnDecision> _selectionTcs;

    /// <summary>
    /// Raised before a call to <see cref="GetSelectionAsync"/> of this <see cref="Decider"/> returns.
    /// </summary>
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
        try
        {
            _selectionTcs.SetResult(decision);
        }
        catch (InvalidOperationException exception)
        {
            throw new InvalidOperationException("Decision task was already completed.", exception)
            {
                Data =
                {
                    [string.Join('.', nameof(Decider), nameof(Decide), "Decision")] = decision,
                    [string.Join('.', nameof(Decider), nameof(Decide), "CurrentRequest")] = CurrentRequest,
                },
            };
        }
    }

    public Task<TurnDecision> GetSelectionAsync(PlayerDecisionRequest request, CancellationToken cancellationToken)
    {
        OnDeciding(request);
        return _selectionTcs.Task.WaitAsync(cancellationToken);
    }

    private void OnDeciding(PlayerDecisionRequest e)
    {
        CurrentRequest = e;
        _selectionTcs = new TaskCompletionSource<TurnDecision>();
        Console.Out.WriteLine($"Deciding for: {e.User}");
        Deciding?.Invoke(this, e);
    }
}