using System.Text;
using BenchmarkDotNet.Running;
using StringsCompositionBenchmark;

BenchmarkRunner.Run<Benchmark>();
//
// var document = Tags.Html([
//     Tags.Head([Tags.Title([Text.From("Site name")])]),
//     Tags.Body([
//         Tags.Div([
//             Tags.Div([
//                 Text.From("User name")
//             ], new Dictionary<string, string> { { "style", "background: red" } })
//         ], new Dictionary<string, string> { { "style", "background: black" } }),
//         Tags.Div([
//             Text.From("Description")
//         ]),
//         Tags.Div([
//             Text.From("Field 1")
//         ]),
//         Tags.Div([
//             Text.From("Field 2")
//         ]),
//         Tags.Div([
//             Text.From("Field 3")
//         ]),
//         Tags.Div([
//             Text.From("Field 4")
//         ])
//     ])
// ]);
//
// var stringBuilder = new StringBuilder();
// document.Visit(new StringBuilderRendering(stringBuilder));
//
// var composedDocument = stringBuilder.ToString();
// var interpolatedDocument = document.Visit(new StringInterpolationRendering());
//
// Console.WriteLine(String.Equals(composedDocument, interpolatedDocument, StringComparison.Ordinal));