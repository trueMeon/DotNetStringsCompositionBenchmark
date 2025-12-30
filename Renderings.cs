using System.Text;

namespace StringsCompositionBenchmark;

public record Unit
{
    public static Unit Value { get; } = new();

    private Unit()
    {
    }
}

public class StringBuilderRendering(StringBuilder stringBuilder) : IEntryRendering<Unit>
{
    public Unit Render(Text text)
    {
        stringBuilder.Append(text.Value);
        return Unit.Value;
    }

    public Unit Render(Tag tag)
    {
        stringBuilder.Append("<");
        stringBuilder.Append(tag.Name);
        RenderTagAttributes(tag.Attributes);
        stringBuilder.Append(">");

        RenderTagChildren(tag.Children);

        stringBuilder.Append("</");
        stringBuilder.Append(tag.Name);
        stringBuilder.Append(">");

        return Unit.Value;
    }

    public void RenderTagAttributes(IReadOnlyDictionary<string, string> attributes)
    {
        foreach (var (name, value) in attributes)
        {
            stringBuilder.Append(" ");
            stringBuilder.Append(name);
            stringBuilder.Append("=\"");
            stringBuilder.Append(value);
            stringBuilder.Append('"');
        }
    }

    public void RenderTagChildren(IEnumerable<IEntry> children)
    {
        foreach (var child in children)
        {
            child.Visit(this);
        }
    }
}

public class StringInterpolationRendering : IEntryRendering<string>
{
    public string Render(Text text)
    {
        return text.Value;
    }

    public string Render(Tag tag)
    {
        var attributes = string.Join(string.Empty, tag.Attributes.Select(a => $" {a.Key}=\"{a.Value}\""));
        var childrenResult = string.Join(string.Empty, tag.Children.Select(c => c.Visit(this)));
        return $"<{tag.Name}{attributes}>{childrenResult}</{tag.Name}>";
    }
}