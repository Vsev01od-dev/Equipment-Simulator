using CommunityToolkit.Mvvm.Messaging.Messages;
using EquipmentSimulator.Shared.Models;
using System.Collections.Generic;

namespace EquipmentSimulator.Desktop.Messages
{
    public class JobsUpdatedMessage : ValueChangedMessage<List<MeasurementJob>>
    {
        public JobsUpdatedMessage(List<MeasurementJob> value) : base(value)
        {
        }
    }
}
