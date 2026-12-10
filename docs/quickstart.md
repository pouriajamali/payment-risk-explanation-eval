# Quickstart

From the extracted source and evidence ZIP, enter the project directory. Use the .NET 10 SDK (verified with **10.0.303**). Restore has no external package sources or dependencies.

```sh
dotnet --version
dotnet build src/PaymentRiskEval -c Release
dotnet run --project tests/PaymentRiskEval.Tests -c Release
dotnet run --project src/PaymentRiskEval -c Release --no-build -- development replay-dev
```

Use a new output directory name for each replay. Open `replay-dev/index.html` in a browser. The standalone demo and JSON excerpts also come pre-generated in the release. The CLI retains one JSON record of the case evidence, both method scores, score reasons and aggregate counts. The HTML embeds that same JSON.

The development run writes 4 cases. Expect 2 template omissions and 0 recorded-model omissions. Both methods have 0 unsupported claims and 0 review errors. Select **D01** and expand the manual negative control to see the unsupported-inference reason. Select **D02** for the side-by-side case with conflicting evidence.

The CLI exits `0` on a successful scoring run, `1` on invalid data, hash mismatch or an I/O error, and `2` on invalid usage. A successful run can still contain scored errors. The check executable exits nonzero on a failed assertion.
