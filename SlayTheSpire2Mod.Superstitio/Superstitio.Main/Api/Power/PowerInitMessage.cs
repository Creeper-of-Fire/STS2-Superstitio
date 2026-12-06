using MegaCrit.Sts2.Core.Entities.Powers;

namespace Superstitio.Api.Power;

/// <summary>
/// 用于初始化能力基本属性的记录类型
/// </summary>
public record PowerInitMessage
{
    /// <summary>
    /// 定义能力实例的初始化堆叠风格
    /// 同时决定了 UI 显示行为和引擎实例化行为
    /// </summary>
    public enum StackStyle
    {
        /// <summary>
        /// 可堆叠、堆叠显示，全局唯一实例
        /// <see cref="StackType"/> = <see cref="PowerStackType.Counter"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.None"/>
        /// 行为：多次施加时合并到同一个实例，Amount数值累加，UI显示累计数值
        /// </summary>
        Normal,

        /// <summary>
        /// 显示数量，但每次应用都产生不同的实例
        /// <see cref="StackType"/> = <see cref="PowerStackType.Counter"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.Instanced"/>
        /// 行为：每次施加创建独立的实例，每个实例有自己的Amount数值，UI分别显示各自的数值
        /// 适用：多个独立来源的效果（如多张 TheBomb）
        /// </summary>
        MultiCounter,

        /// <summary>
        /// 不可堆叠，不显示数量，不可重复应用
        /// <see cref="StackType"/> = <see cref="PowerStackType.Single"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.None"/>
        /// 行为：只能存在一个实例，不显示Amount数值
        /// </summary>
        Singular,

        /// <summary>
        /// 不显示数量，每次应用都产生不同的实例
        /// <see cref="StackType"/> = <see cref="PowerStackType.Single"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.Instanced"/>
        /// 行为：每次施加创建独立的实例，但不显示Amount数值
        /// 适用：多个独立来源的光环效果
        /// </summary>
        MultiSingular,

        /// <summary>
        /// 按施加来源分实例，同来源累加显示
        /// <see cref="StackType"/> = <see cref="PowerStackType.Counter"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.InstancedPerApplier"/>
        /// 行为：同一来源施加时叠加，不同来源各自独立实例，分别显示数值
        /// 适用：多人模式下各玩家独立追踪的层数效果
        /// </summary>
        PerApplierCounter,

        /// <summary>
        /// 按施加来源分实例，同来源不累加
        /// <see cref="StackType"/> = <see cref="PowerStackType.Single"/>, <see cref="InstanceType"/> = <see cref="PowerInstanceType.InstancedPerApplier"/>
        /// 行为：同一来源只能维持一层，不同来源各自独立实例
        /// 适用：多人模式下按玩家区分的标志性效果
        /// </summary>
        PerApplierSingular
    }

    /// <summary></summary>
    public required PowerType Type { get; init; }

    /// <summary></summary>
    public required StackStyle InitStackType { get; init; } = StackStyle.Normal;

    /// <summary>
    /// 叠加类型，Counter 表示可叠加显示数值，Single 表示不可叠加
    /// </summary>
    public PowerStackType StackType => this.InitStackType switch
    {
        StackStyle.MultiCounter or StackStyle.Normal or StackStyle.PerApplierCounter => PowerStackType.Counter,
        _ => PowerStackType.Single
    };

    /// <summary>
    /// 实例化模式，控制同一个 Power 在同一个生物上能否有多个独立实例
    /// 从 <see cref="InitStackType"/> 自动推导
    /// </summary>
    public PowerInstanceType InstanceType => this.InitStackType switch
    {
        StackStyle.MultiCounter or StackStyle.MultiSingular => PowerInstanceType.Instanced,
        StackStyle.PerApplierCounter or StackStyle.PerApplierSingular => PowerInstanceType.InstancedPerApplier,
        _ => PowerInstanceType.None
    };
}
