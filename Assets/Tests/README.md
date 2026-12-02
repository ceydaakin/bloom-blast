# Tests

`EditMode/` holds the NUnit tests for [Core](../Scripts/Core/README.md): 39 tests across
`BoardTests`, `GameTests`, `BotAndToughCrateTests` and `GardenTests`, with `FixedRandom` for scripted
randomness.

The same files run in two places:

```sh
dotnet test tests-dotnet/Core.Tests.csproj                                      # plain .NET, about 1 s
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml   # Unity
```

What each file covers, and how the tests were checked against mutations, is in
[docs/testing.md](../../docs/testing.md).

Writing a new test:
- Build a board with `BoardText.Parse("rrg", "gcb")`. Rows are listed top first, and `c` is a crate.
- Hand it a `FixedRandom(...)` listing the colours that should fall in.
- Assert on the returned `MoveResult` or the next board.
