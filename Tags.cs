using System.Collections.Frozen;

namespace StringsCompositionBenchmark;

public interface IEntryRendering<T>
{
    T Render(Text text);
    T Render(Tag tag);
}

public interface IEntry
{
    T Visit<T>(IEntryRendering<T> rendering);
}

public record Text(string Value) : IEntry
{
    public T Visit<T>(IEntryRendering<T> rendering)
    {
        return rendering.Render(this);
    }

    public static Text From(string value) => new(value);
}

public class Tag(
    string name,
    IEnumerable<IEntry>? children = null,
    IReadOnlyDictionary<string, string>? attributes = null)
    : IEntry
{
    public string Name => name;
    public IEnumerable<IEntry> Children => children ?? [];
    public IReadOnlyDictionary<string, string> Attributes => attributes ?? FrozenDictionary<string, string>.Empty;

    public T Visit<T>(IEntryRendering<T> rendering)
    {
        return rendering.Render(this);
    }
}

public static class Tags
{
    public static Tag Html(
        IEnumerable<IEntry>? children = null,
        IReadOnlyDictionary<string, string>? attributes = null
    ) => new("html", children, attributes);

    public static Tag Head(
        IEnumerable<IEntry>? children = null,
        IReadOnlyDictionary<string, string>? attributes = null
    ) => new("head", children, attributes);

    public static Tag Body(
        IEnumerable<IEntry>? children = null,
        IReadOnlyDictionary<string, string>? attributes = null
    ) => new("body", children, attributes);

    public static Tag Title(
        IEnumerable<IEntry>? children = null,
        IReadOnlyDictionary<string, string>? attributes = null
    ) => new("title", children, attributes);

    public static Tag Div(
        IEnumerable<IEntry>? children = null,
        IReadOnlyDictionary<string, string>? attributes = null
    ) => new("div", children, attributes);
}