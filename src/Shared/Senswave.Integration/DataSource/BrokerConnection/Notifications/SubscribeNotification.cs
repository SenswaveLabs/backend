using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senswave.Integration.DataSource.BrokerConnection.Notifications;

public class SubscribeNotification
{
    public Guid BrokerId { get; set; }
    public string Topic { get; set; } = string.Empty;
}
