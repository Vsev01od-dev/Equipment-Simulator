using CommunityToolkit.Mvvm.Messaging.Messages;
using EquipmentSimulator.Shared.Events;
using System.Collections.Generic;

namespace EquipmentSimulator.Desktop.Messages
{
    public class EventsUpdatedMessage : ValueChangedMessage<List<EquipmentEvent>>
    {
        public EventsUpdatedMessage(List<EquipmentEvent> value) : base(value)
        {
        }
    }
}
