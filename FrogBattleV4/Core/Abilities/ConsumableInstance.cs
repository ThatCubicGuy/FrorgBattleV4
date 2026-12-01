namespace FrogBattleV4.Core.Abilities;

public record ConsumableInstance(ConsumableId Id)
{
    public int UseCount
    {
        get;
        set => field = int.Max(value, 0);
    }

    public int Cooldown
    {
        get;
        set => field = int.Max(value, 0);
    }
}