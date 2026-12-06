using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Superstitio.Api.Power;
using Superstitio.Main.Base;

namespace Superstitio.Main.Features.Milk;

/// <summary>
/// 在下一次攻击后，给予被攻击者[blue]{Amount}[/blue]点临时生命。（目前以格挡代替）
/// TODO 临时生命还没有做好。或者也许召唤一个召唤物？
/// </summary>
public class MilkPower() : SuperstitioBasePower(new PowerInitMessage
{
    Type = PowerType.Debuff,
    InitStackType = PowerInitMessage.StackStyle.Normal
})
{
    /// <inheritdoc />
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != this.Owner)
            return;
        foreach (var hitResult in command.Results)
        {
            foreach (var result in hitResult)
            {
                await CreatureCmd.GainBlock(result.Receiver, this.Amount, BlockProps.nonCardUnpowered, null, fast: true);
            }
        }
    }
}