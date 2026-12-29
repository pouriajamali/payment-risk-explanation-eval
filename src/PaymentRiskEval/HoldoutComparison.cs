namespace PaymentRiskEval;

public sealed record HoldoutCaseComparison(string CaseId, PaymentCase Payment, string Scenario, MethodScore SingleReason,
    MethodScore AllSignals, MethodScore RecordedCodex);
public sealed record HoldoutComparisonReport(string ReferenceCommit, string InputSha256, string OracleSha256,
    string ResponseSha256,
    Totals SingleReason, Totals AllSignals, Totals RecordedCodex, HoldoutCaseComparison[] Cases);

public static class HoldoutComparison
{
    public static HoldoutComparisonReport Run(string directory)
    {
        const string referenceCommit = "d9a9db2ea2cf6a94671db27262d18215f41f2170";
        const string inputSha = "723f58160e960699ed914b9dcfb0858384bf541baea06bea0f79467cc45060bf";
        const string oracleSha = "e8a3029d5267c2e21597840cf22c7a58b0515f504202653d8eea37fbf32a7044";
        const string responseSha = "88c6f9a90e8a5586aab9eb6510082f17a04b9d10e339ff9d2f230eaf21c4cf50";
        var historical = Replay.Run(directory, "holdout");
        var allSignals = Replay.Run(directory, "holdout", Baseline.ExplainAll);
        foreach (var capture in new[] { historical.Capture, allSignals.Capture })
        {
            if (!capture.InputSha256.Equals(inputSha, StringComparison.OrdinalIgnoreCase) ||
                !capture.OracleSha256.Equals(oracleSha, StringComparison.OrdinalIgnoreCase) ||
                !capture.ResponseSha256.Equals(responseSha, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("This comparison requires the frozen v0.2.0 cases, oracle and response.");
        }
        var cases = historical.Cases.Zip(allSignals.Cases, (original, expanded) =>
            new HoldoutCaseComparison(original.Payment.Id, original.Payment, original.Scenario,
                original.Baseline, expanded.Baseline, original.Model)).ToArray();
        return new HoldoutComparisonReport(referenceCommit, inputSha, oracleSha, responseSha,
            historical.Baseline, allSignals.Baseline, historical.Model, cases);
    }
}
