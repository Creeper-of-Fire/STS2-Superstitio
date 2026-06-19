using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Superstitio.Api.DynamicVars.Extensions;

namespace Superstitio.Api.Extensions;

/// <summary>
/// <see cref="PowerCmd"/> 的扩展方法，目标是修复某种意义不明的改动
/// </summary>
public static class PowerCmdWhyYouMFChangeItIllBringItBackExtensions
{
    extension(PowerCmd)
    {
        /// <summary>
        /// 对单个生物应用力量（自动使用 <see cref="ThrowingPlayerChoiceContext"/>）
        /// </summary>
        public static async Task<T?> Apply<T>(
            Creature target,
            decimal amount,
            Creature? applier,
            CardModel? cardSource,
            bool silent = false
        ) where T : PowerModel
        {
            return await PowerCmd.Apply<T>(
                new ThrowingPlayerChoiceContext(),
                target,
                amount,
                applier,
                cardSource,
                silent
            );
        }

        /// <summary>
        /// 对多个生物应用力量（自动使用 <see cref="ThrowingPlayerChoiceContext"/>）
        /// </summary>
        public static async Task<IReadOnlyList<T>> Apply<T>(
            IEnumerable<Creature> targets,
            decimal amount,
            Creature? applier,
            CardModel? cardSource,
            bool silent = false
        ) where T : PowerModel
        {
            return await PowerCmd.Apply<T>(
                new ThrowingPlayerChoiceContext(),
                targets,
                amount,
                applier,
                cardSource,
                silent
            );
        }

        /// <summary>
        /// 对已有 PowerModel 实例应用力量（自动使用 <see cref="ThrowingPlayerChoiceContext"/>）
        /// 用于非泛型场景（如预先创建的 Power 实例）
        /// </summary>
        public static async Task Apply(
            PowerModel power,
            Creature target,
            decimal amount,
            Creature? applier,
            CardModel? cardSource,
            bool silent = false)
        {
            await PowerCmd.Apply(
                new ThrowingPlayerChoiceContext(),
                power,
                target,
                amount,
                applier,
                cardSource,
                silent
            );
        }
    }
}

/// <summary>
/// <see cref="PowerCmd"/> 的扩展方法
/// </summary>
public static class PowerCmdExtensions
{
    extension(PowerCmd)
    {
        /// <summary>
        /// 以卡牌对目标应用力量
        /// </summary>
        public static async Task<T?> DecreByCard<T>(
            CardModel card,
            Creature target,
            decimal? amount = null,
            bool silent = false
        ) where T : PowerModel
        {
            return await PowerCmd.Apply<T>(
                target: target,
                amount: -(amount ?? card.DynamicVars.GetVarOrThrow(typeof(T).Name).BaseValue),
                applier: card.Owner.Creature,
                cardSource: card,
                silent: silent
            );
        }

        /// <summary>
        /// 以卡牌减少目标力量
        /// </summary>
        public static async Task<T?> ApplyByCard<T>(
            CardModel card,
            Creature target,
            decimal? amount = null,
            bool silent = false
        ) where T : PowerModel
        {
            return await PowerCmd.Apply<T>(
                target: target,
                amount: amount ?? card.DynamicVars.GetVarOrThrow(typeof(T).Name).BaseValue,
                applier: card.Owner.Creature,
                cardSource: card,
                silent: silent
            );
        }
    }
}