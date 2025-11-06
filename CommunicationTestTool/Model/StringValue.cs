using ReactiveUI;

namespace CommunicationTestTool.Model;

public class StringValue(string key, string value) : ReactiveObject
{
    private string _key = key;
    private string _value = value;

    public string Key
    {
        get => _key;
        set => this.RaiseAndSetIfChanged(ref _key, value);
    }

    public string Value
    {
        get => _value;
        set => this.RaiseAndSetIfChanged(ref _value, value);
    }
}