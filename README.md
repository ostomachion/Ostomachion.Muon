# Ostomachion.Muon

The [solution](Ostomachion.Muon.slnx) contains two C# libraries and their xUnit test projects.

| Library | Tests |
| --- | --- |
| [Muon](src/Muon) | [Muon.Tests](tests/Muon.Tests) |
| [KleeneExpressions](src/KleeneExpressions) | [KleeneExpressions.Tests](tests/KleeneExpressions.Tests) |

## Muon nodes

A `MuNode` has a string label and two immutable, ordered child lists, `Head` and `Body`. Omit either list to leave it empty.

A label can be any non-null .NET string, including the empty string. The node preserves its UTF-16 code units exactly and carries no external encoding metadata. Schema rules can define which labels are valid and which count as equivalent, for example by comparing their NFC forms. A notation can define its own syntax and defaults for representing labels.

## Development

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). The minimum SDK version is set in [global.json](global.json).

Build from the repository root with `dotnet build`. Run the Muon tests with `dotnet test --project tests/Muon.Tests`. Once KleeneExpressions also has tests, run both projects with `dotnet test`.
