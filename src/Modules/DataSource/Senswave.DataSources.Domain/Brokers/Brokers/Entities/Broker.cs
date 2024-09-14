using Senswave.Abstractions.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Entities;

public class Broker : AuditableEntity
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public IList<Subscribtion> Subscribtions { get; set; } = [];
    public IList<Session> Sessions { get; set; } = [];

    [Required]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    [MinLength(EntitiesConst.Names.MinLength)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(EntitiesConst.Descriptions.MaxLength)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public BrokerInfo BrokerInfo { get; set; } = new();
}
