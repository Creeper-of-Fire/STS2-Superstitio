using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Superstitio.Api.DynamicVars.Extensions;
using Superstitio.Main.Features.Corruptus;

namespace Superstitio.Main.DynamicVars;

/// <summary>
/// 移除腐朽的数值。
/// </summary>
/// <remarks>
/// 语义上它是“格挡的另一个方案”：卡牌上表现出来的就是一个可被修饰的数值，
/// 只是它最终不用于授予格挡，而是交给
/// <see cref="CorruptusManager.DecreaseCorruptus(Creature, BlockVar, Creature, CardModel, CardPlay, bool)"/>。
/// 因此从 <see cref="BlockVar"/> 派生，完整保留格挡的预览计算。
/// <para>
/// <paramref name="props"/> 必须由调用点显式给出：预览阶段由
/// <see cref="BlockVar.UpdateCardPreview"/> 交给 <see cref="Hook.ModifyBlock"/>，
/// 应用阶段由 <see cref="CorruptusManager.DecreaseCorruptus(Creature, BlockVar, Creature, CardModel, CardPlay, bool)"/>
/// 交给同一个 <see cref="Hook.ModifyBlock"/>。两条路径都必须经过它，
/// 因此它不是一个可以替调用点预设的值。
/// </para>
/// </remarks>
/// <param name="amount">要移除的腐朽层数。</param>
/// <param name="props">这个数值的属性，预览与应用阶段都会交给 <see cref="Hook.ModifyBlock"/>。</param>
/// <param name="name">动态变量的键名，留空则使用 <see cref="DefaultName"/>。</param>
public class CorruptusRemoveVar(decimal amount, ValueProp props, string? name = null)
    : BlockVar(name ?? DefaultName, amount, props)
{
    /// <summary>
    /// 默认名称
    /// </summary>
    public static readonly string DefaultName = CorruptusRemoveVar.DynamicVarName;
}

/// <summary>
/// 为动态变量集添加获取移除腐朽动态变量的扩展方法
/// </summary>
public static class CorruptusRemoveVarExtensions
{
    extension(DynamicVarSet dynamicVarSet)
    {
        /// <summary>
        /// 获取移除腐朽动态变量
        /// </summary>
        public CorruptusRemoveVar CorruptusRemove =>
            dynamicVarSet.GetVarOrThrow<CorruptusRemoveVar>(CorruptusRemoveVar.DefaultName);
    }
}
