namespace Aegis.Core.State;

public sealed class DeviceStateStore
{
    private readonly List<DeviceStateRecord> _history = [];

    public DeviceStateRecord? Current => _history.LastOrDefault();
    public IReadOnlyList<DeviceStateRecord> History => _history;

    public void Capture(DeviceStateRecord record)
    {
        _history.Add(record);
        if (_history.Count > 500)
        {
            _history.RemoveRange(0, _history.Count - 500);
        }
    }
}
