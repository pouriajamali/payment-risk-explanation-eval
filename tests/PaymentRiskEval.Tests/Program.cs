using System.Text.Json;
using PaymentRiskEval;

var checks = 0;
void Equal<T>(T expected, T actual, string label)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"{label}: expected {expected}, got {actual}.");
    Console.WriteLine($"PASS {label}: expected {expected}; actual {actual}");
    checks++;
}

var directory = Path.Combine("fixtures", "development");
var report = Replay.Run(directory, "development");
Equal(new Totals(4, 0, 2, 0, 0), report.Baseline, "development template totals");
Equal(new Totals(4, 0, 0, 0, 0), report.Model, "development recorded model totals");

var reference = report.Cases.Single(item => item.Payment.Id == "D01");
var control = reference.NegativeControl ?? throw new InvalidOperationException("Negative control is absent.");
Equal(false, control.Claims.Single().Supported, "valid evidence cannot establish takeover");
Equal("E1", control.Claims.Single().EvidenceIds.Single(), "negative control cites existing E1");
Equal(false, control.MaterialSignals.Single().Covered, "unsupported claim does not satisfy coverage");
Equal("not-needed", control.HumanReview.Outcome, "review scored independently of a wrong claim");

var conflict = report.Cases.Single(item => item.Payment.Id == "D02");
Equal("recognized_device", conflict.Baseline.MaterialSignals.Single(x => !x.Covered).Code,
    "conflicting case omits the secondary signal in the template");
Equal("requested-as-expected", conflict.Model.HumanReview.Outcome, "conflict asks for review");
var insufficient = report.Cases.Single(item => item.Payment.Id == "D03");
Equal("requested-as-expected", insufficient.Baseline.HumanReview.Outcome, "missing signal gets review");

var oracles = JsonSerializer.Deserialize<Oracle[]>(File.ReadAllText(Path.Combine(directory, "oracle.json")), Replay.Json)!;
var conflictOracle = oracles.Single(item => item.CaseId == "D02");
var swapped = Evaluator.Score(conflict.Payment, conflictOracle,
    new Explanation("D02", [new Claim("new_beneficiary", ["E2"])], false));
Equal(false, swapped.Claims.Single().Supported, "existing but wrong citation rejected");
Equal("missed", swapped.HumanReview.Outcome, "omitted human review on conflict");

var firstOracle = oracles.Single(item => item.CaseId == "D01");
foreach (var (label, citations) in new (string, string[])[]
         { ("absent", []), ("unknown", ["E99"]), ("repeated", ["E1", "E1"]) })
{
    var invalid = Evaluator.Score(reference.Payment, firstOracle,
        new Explanation("D01", [new Claim("new_beneficiary", citations)], true));
    Equal(false, invalid.Claims.Single().Supported, $"{label} citations rejected");
    Equal("unnecessary", invalid.HumanReview.Outcome, $"{label} case independently scores over-escalation");
}

var missing = Baseline.Explain(reference.Payment with { Evidence = [] });
Equal(0, missing.Claims.Length, "reason code alone emits zero claims");
Equal(true, missing.RequestReview, "empty evidence requests review");
Console.WriteLine($"{checks} local checks passed.");
