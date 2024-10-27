namespace Senswave.Devices.Domain.Devices.Types.Switch;

public static class SwitchTileStateExtensions
{
    public static string FromSwitchTileState(this SwitchTileState state) => state switch
    {
        SwitchTileState.Unknown => "Unknown",
        SwitchTileState.Off => "Off",
        SwitchTileState.On => "On",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
    };

    public static SwitchTileState ToSwitchTileState(this string state) => state switch
    {
        "Unknown" => SwitchTileState.Unknown,
        "Off" => SwitchTileState.Off,
        "On" => SwitchTileState.On,
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
    };
}
