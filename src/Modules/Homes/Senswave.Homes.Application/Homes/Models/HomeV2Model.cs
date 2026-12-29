using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Models;

public class HomeV2Model
{
    public Home Home { get; set; } = new();

    public bool CanManage { get; set; }

    public List<DataSourceModel> DataSources { get; set; } = [];
}
