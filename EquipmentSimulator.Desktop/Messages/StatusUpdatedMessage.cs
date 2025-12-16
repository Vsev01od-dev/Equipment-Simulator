using CommunityToolkit.Mvvm.Messaging.Messages;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Desktop.Messages
{
    public class StatusUpdatedMessage : ValueChangedMessage<ProbeStation>
    {
        public StatusUpdatedMessage(ProbeStation value) : base(value)
        {
        }
    }
}
