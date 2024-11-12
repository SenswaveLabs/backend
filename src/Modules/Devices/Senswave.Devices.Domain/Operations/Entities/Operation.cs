using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Operations.Entities;

public class Operation : AuditableEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; }

    public Guid DataSourceReferenceId { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    // TODO: Remove obsolete property
    public bool IsJsonMatch { get; set; } 
    public OperationType OperationType { get; set; }

    [MaxLength(EntitiesConst.Configuration.MaxLenght)]
    public string OperationConfiguration { get; set; } = string.Empty;

    public IList<OperationValue> OperationValues { get; set; } = [];
}
