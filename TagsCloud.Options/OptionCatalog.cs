using System.Reflection;

namespace TagsCloud.Options;

public sealed record OptionEntry(string Key, string Description, Type Implementation);

public static class OptionCatalog<TService>
{
    private static readonly Dictionary<string, OptionEntry> Options = Discover();

    public static IReadOnlyCollection<OptionEntry> All => Options.Values;

    public static Type GetImplementation(string key) =>
        Options.TryGetValue(key, out var entry)
            ? entry.Implementation
            : throw new ArgumentException(
                $"Неизвестный вариант '{key}' для {typeof(TService).Name}. " +
                $"Доступны: {string.Join(", ", Options.Keys.Order())}", nameof(key));

    private static Dictionary<string, OptionEntry> Discover()
    {
        var result = new Dictionary<string, OptionEntry>(StringComparer.OrdinalIgnoreCase);

        var candidates = typeof(TService).Assembly.GetTypes().Where(t =>
            t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } &&
            typeof(TService).IsAssignableFrom(t));

        foreach (var type in candidates)
        {
            var attr = type.GetCustomAttribute<OptionKeyAttribute>();
            if (attr is null) continue;

            if (!result.TryAdd(attr.Key, new OptionEntry(attr.Key, attr.Description, type)))
                throw new InvalidOperationException(
                    $"Ключ '{attr.Key}' для {typeof(TService).Name} используется дважды: " +
                    $"{result[attr.Key].Implementation.Name} и {type.Name}.");
        }

        return result;
    }
}