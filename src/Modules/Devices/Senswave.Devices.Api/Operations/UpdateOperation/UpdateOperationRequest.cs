namespace Senswave.Devices.Api.Operations.UpdateOperation;

/// <summary>
/// Fields that are not sent stay unchanged. The type and the settings that give a value its
/// meaning are not part of this contract and cannot change.
/// </summary>
public class UpdateOperationRequest
{
    public string? Name { get; set; }

    public Guid? DataSourceReferenceId { get; set; }

    public string? Topic { get; set; }

    public bool? IsJson { get; set; }

    public string[]? JsonNames { get; set; }

    public bool? SaveOnUserAction { get; set; }
}
