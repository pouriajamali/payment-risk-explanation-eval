# Quickstart

From the extracted source and evidence ZIP, enter the project directory. Use the .NET 10 SDK (verified with **10.0.303**). Restore has no external package sources or dependencies.

```sh
dotnet --version
dotnet build src/PaymentRiskEval -c Release
dotnet run --project tests/PaymentRiskEval.Tests -c Release
dotnet run --project src/PaymentRiskEval -c Release --no-build -- development replay-dev
dotnet run --project src/PaymentRiskEval -c Release --no-build -- holdout replay-holdout
```

Use a new output directory name for each replay. Open `replay-dev/index.html` or `replay-holdout/index.html` in a browser. The standalone demo and JSON excerpts also come pre-generated in the release. The CLI retains one JSON record of the case evidence, both method scores, score reasons and aggregate counts. The HTML embeds that same JSON.

- **Development (`replay-dev`):** 4 cases, 2 template omissions, 0 recorded-model omissions. Select **D01** and expand the manual negative control for the unsupported-inference reason. Select **D02** for the conflicting evidence example.
- **Holdout (`replay-holdout`):** 6 cases, 5 template omissions, 0 recorded-model omissions. Select **H06** for the empty-evidence example.

Both methods record 0 unsupported claims, 0 missed reviews and 0 unnecessary reviews on each split. The manual negative control is scored separately.

The CLI exits `0` on a successful scoring run, `1` on invalid data, hash mismatch or an I/O error, and `2` on invalid usage. A successful run can still contain scored errors. The check executable exits nonzero on a failed assertion.
