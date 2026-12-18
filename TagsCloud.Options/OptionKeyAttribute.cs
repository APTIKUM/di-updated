namespace TagsCloud.Options;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class OptionKeyAttribute(string key, string description) : Attribute
{
    public string Key { get; } = key;
    public string Description { get; } = description;
}