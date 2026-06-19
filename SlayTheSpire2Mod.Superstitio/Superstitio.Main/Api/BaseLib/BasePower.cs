using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using Superstitio.Api.Power;

namespace Superstitio.Api.BaseLib;

/// <summary>
/// 基础的 Power
/// </summary>
/// <param name="powerInitMessage"></param>
public abstract class BasePower(PowerInitMessage powerInitMessage) : CustomPowerModel
{
    /// <summary>
    /// Buff或Debuff
    /// </summary>
    public override PowerType Type { get; } = powerInitMessage.Type;

    /// <summary>
    /// 叠加类型，Counter表示可叠加，Single表示不可叠加
    /// </summary>
    public override PowerStackType StackType { get; } = powerInitMessage.StackType;

    /// <summary>
    /// 实例化模式，控制同一个 Power 在同一个生物上能否有多个独立实例
    /// <list type="bullet">
    ///   <item><description><see cref="PowerInstanceType.None"/>：全局唯一，多次施加叠加到同一实例</description></item>
    ///   <item><description><see cref="PowerInstanceType.Instanced"/>：每次施加创建独立实例（如 TheBomb）</description></item>
    ///   <item><description><see cref="PowerInstanceType.InstancedPerApplier"/>：同来源叠加，不同来源各自独立（多人模式）</description></item>
    /// </list>
    /// 从 <see cref="PowerInitMessage.InitStackType"/> 自动推导，见 <see cref="PowerInitMessage.InstanceType"/>
    /// </summary>
    public override PowerInstanceType InstanceType => powerInitMessage.InstanceType;
}