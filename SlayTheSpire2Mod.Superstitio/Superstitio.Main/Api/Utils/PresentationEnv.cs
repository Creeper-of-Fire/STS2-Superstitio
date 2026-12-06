using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Superstitio.Api.Utils;

/// <summary>
/// 表现层（Godot 节点与动画）的可用性判定。
/// 逻辑侧在创建任何 Godot 节点之前都应该先问过这里。
/// </summary>
public static class PresentationEnv
{
    /// <summary>
    /// 是否处于无头（无交互）模式，例如单元测试或自动战斗。
    /// </summary>
    public static bool IsHeadless => NonInteractiveMode.IsActive;

    /// <summary>
    /// 表现层是否可用：非无头，且当前存在战斗房间节点。
    /// 表现层不可用时，逻辑应当照常进行，但不得创建任何 Godot 节点。
    /// </summary>
    public static bool IsPresentationAvailable => !IsHeadless && NCombatRoom.Instance is not null;
}
