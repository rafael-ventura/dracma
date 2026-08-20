using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dracma.Shared.Redaction;

public sealed class Redactor(byte[] pepper)
{
    private static readonly ConcurrentDictionary<Type, RedactionPlan> _plans = new();

    public string Serialize<T>(T value)
    {
        var plan = _plans.GetOrAdd(typeof(T), BuildPlan);
        if (plan.Rules.Count == 0)
            return JsonSerializer.Serialize(value);

        var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
            JsonSerializer.Serialize(value))!;

        foreach (var (propName, mode) in plan.Rules)
        {
            if (!dict.TryGetValue(propName, out var elem)) continue;
            var raw = elem.GetString() ?? "";
            dict[propName] = mode switch
            {
                RedactMode.Omit  => JsonDocument.Parse("null").RootElement,
                RedactMode.Mask  => JsonDocument.Parse($"\"{Mask(raw)}\"").RootElement,
                RedactMode.Last4 => JsonDocument.Parse($"\"{Last4(raw)}\"").RootElement,
                RedactMode.Hash  => JsonDocument.Parse($"\"{Hmac(raw)}\"").RootElement,
                _                => elem,
            };
        }

        // remove Omit fields entirely
        foreach (var key in plan.Rules.Where(r => r.Value == RedactMode.Omit).Select(r => r.Key))
            dict.Remove(key);

        return JsonSerializer.Serialize(dict);
    }

    private static RedactionPlan BuildPlan(Type type)
    {
        var rules = new Dictionary<string, RedactMode>();
        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var attr = prop.GetCustomAttribute<RedactAttribute>();
            if (attr is null) continue;
            // JSON property name (respects JsonPropertyNameAttribute)
            var jsonName = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                ?? JsonNamingPolicy.CamelCase.ConvertName(prop.Name);
            rules[jsonName] = attr.Mode;
        }
        return new RedactionPlan(rules);
    }

    private static string Mask(string value) =>
        value.Length <= 4 ? "****" : new string('*', value.Length - 4) + value[^4..];

    private static string Last4(string value) =>
        value.Length <= 4 ? value : "****" + value[^4..];

    private string Hmac(string value) =>
        "hmac:" + Convert.ToHexString(
            HMACSHA256.HashData(pepper, Encoding.UTF8.GetBytes(value)))[..12].ToLowerInvariant();

    private sealed record RedactionPlan(Dictionary<string, RedactMode> Rules);
}
