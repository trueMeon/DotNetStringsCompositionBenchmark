using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace StringsCompositionBenchmark;

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
public class Benchmark
{
    private IEntry _document;

    [GlobalSetup]
    public void Setup()
    {
        _document = Tags.Html([
            Tags.Head([Tags.Title([Text.From("Site name")])]),
            Tags.Body([
                Tags.Div([
                    Tags.Div([
                        Text.From("User name")
                    ], new Dictionary<string, string> { { "style", "background: red" } })
                ], new Dictionary<string, string> { { "style", "background: black" } }),
                Tags.Div([
                    Text.From("Description")
                ]),
                Tags.Div([
                    Text.From("Field 1")
                ]),
                Tags.Div([
                    Text.From("Field 2")
                ]),
                Tags.Div([
                    Text.From("Field 3")
                ]),
                Tags.Div([
                    Text.From("Field 4")
                ])
            ])
        ]);
    }


    [Benchmark(Baseline = true)]
    public string Interpolation()
    {
        return _document.Visit(new StringInterpolationRendering());
    }
    
    [Benchmark]
    public string StringBuilder()
    {
        var sb = new StringBuilder();
        _document.Visit(new StringBuilderRendering(sb));
        return sb.ToString();
    }
}