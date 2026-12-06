using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Superstitio.Api.Extensions;

namespace Superstitio.Main.Features.Corruptus;

/// <summary>
/// 腐朽效果管理器，提供增加和减少腐朽层数的方法。
/// </summary>
public static class CorruptusManager
{
    /// <summary>
    /// 为目标生物增加指定的腐朽层数。
    /// </summary>
    /// <param name="target">目标生物。</param>
    /// <param name="amount">要增加的腐朽层数。</param>
    /// <param name="applier">施加腐朽效果的来源生物（可选）。</param>
    /// <param name="cardSource">来源卡牌（可选）。</param>
    /// <param name="silent">如果为 true，则不显示视觉效果或日志。</param>
    public static async Task<CorruptusPower?> IncreaseCorruptus(
        Creature target,
        decimal amount,
        Creature? applier,
        CardModel? cardSource,
        bool silent = false)
    {
        if (amount <= 0)
            return null;

        return await PowerCmd.Apply<CorruptusPower>(
            target,
            amount,
            applier,
            cardSource,
            silent
        );
    }

    /// <summary>
    /// 为目标生物减少指定的腐朽层数。
    /// </summary>
    /// <param name="target">目标生物。</param>
    /// <param name="amount">要减少的腐朽层数。</param>
    /// <param name="remover">移除腐朽效果的来源生物（可选）。</param>
    /// <param name="cardSource">来源卡牌（可选）。</param>
    /// <param name="silent">如果为 true，则不显示视觉效果或日志。</param>
    public static async Task<CorruptusPower?> DecreaseCorruptus(
        Creature target,
        decimal amount,
        Creature? remover,
        CardModel? cardSource,
        bool silent = false)
    {
        if (amount <= 0)
            return null;

        return await PowerCmd.Apply<CorruptusPower>(
            target,
            -amount,
            remover,
            cardSource,
            silent
        );
    }

    /// <summary>
    /// 为目标生物减少指定的腐朽层数，数值先经过 <see cref="Hook.ModifyBlock"/> 修正。
    /// </summary>
    /// <remarks>
    /// 腐朽移除在语义上是“格挡的另一个方案”，它的数值应当和格挡一样被
    /// <see cref="Hook.ModifyBlock"/> 修正（含附魔加成与各种修正格挡的 Power）。
    /// 否则卡牌预览上显示的数值会和实际生效的数值不一致。
    /// </remarks>
    /// <param name="target">目标生物。</param>
    /// <param name="blockVar">承载要减少的腐朽层数的动态变量。</param>
    /// <param name="remover">移除腐朽效果的来源生物（可选）。</param>
    /// <param name="cardSource">来源卡牌（可选）。</param>
    /// <param name="cardPlay">触发本次移除的出牌对象（可选）。</param>
    /// <param name="silent">如果为 true，则不显示视觉效果或日志。</param>
    public static async Task<CorruptusPower?> DecreaseCorruptus(
        Creature target,
        BlockVar blockVar,
        Creature? remover,
        CardModel? cardSource,
        CardPlay? cardPlay,
        bool silent = false)
    {
        if (target.CombatState is not { } combatState)
            return await DecreaseCorruptus(target, blockVar.BaseValue, remover, cardSource, silent);

        decimal modifiedAmount = Hook.ModifyBlock(
            combatState,
            target,
            blockVar.BaseValue,
            blockVar.Props,
            cardSource,
            cardPlay,
            out _);

        return await DecreaseCorruptus(target, Math.Max(modifiedAmount, 0m), remover, cardSource, silent);
    }
}