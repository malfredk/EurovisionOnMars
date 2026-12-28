using Microsoft.AspNetCore.Components;

namespace EurovisionOnMars.Wasm.Features.GameRules;

public partial class GameRulesPage
{
    [Parameter] public int? PlayerId { get; set; }

    private record BonusPoints(string rank, int pointsAmount);

    private List<BonusPoints> bonusPoints = new List<BonusPoints>()
    {
        new BonusPoints("1", -25),
        new BonusPoints("2", -18),
        new BonusPoints("3", -15),
        new BonusPoints("4", -12),
        new BonusPoints("5", -10),
        new BonusPoints("6", -8),
        new BonusPoints("7", -6),
        new BonusPoints("8", -4),
        new BonusPoints("9", -2),
        new BonusPoints("10", -1),
        new BonusPoints("11-", 0)
    };
}
