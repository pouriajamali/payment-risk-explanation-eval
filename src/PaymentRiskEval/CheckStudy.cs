using System.Text.Json;

namespace PaymentRiskEval;

public sealed record CheckObservation(string Id, string Code, string State, string Tier, string Severity,
    string Observation);
public sealed record CheckCase(string Id, string Kind, long AmountMinor, string Currency, string ReasonCode,
    CheckObservation[] Checks);
public sealed record CheckOracle(Oracle Outcome, string[] ExpectedGapIds);
public sealed record CheckControl(string Id, Explanation Candidate);
public sealed record GapScore(string CheckId, string Check, bool Disclosed, string Reason);
public sealed record CheckScore(MethodScore Explanation, GapScore[] UncheckedSignals);
public sealed record CheckTotals(Totals ExistingMetrics, int UndisclosedUncheckedSignals, int ExpectedDisclosures,
    int ExpectedNoReviewCases);
public sealed record CheckCaseResult(CheckCase Input, string Scenario, CheckScore SingleReason,
    CheckScore AllSignals, CheckScore SeverityAware, ReviewScore AlwaysReview, ReviewScore NeverReview);
public sealed record CheckControlResult(string Id, string CaseId, CheckScore Score);
public sealed record ReviewSensitivity(int RequiredCases, int RoutineCases, int AlwaysMissed, int AlwaysUnnecessary,
    int NeverMissed, int NeverUnnecessary);
public sealed record CheckStudyReport(CheckTotals SingleReason, CheckTotals AllSignals, CheckTotals SeverityAware,
    ReviewSensitivity Sensitivity, CheckCaseResult[] Cases, CheckControlResult[] Controls);

public static class CheckStudy
{
    private const string NotChecked = "not-checked";
    private const string GapClaim = "check_not_performed";

    public static CheckStudyReport Run(string directory)
    {
        var cases = Read<CheckCase[]>(directory, "cases.json");
        var labels = Read<CheckOracle[]>(directory, "oracle.json");
        var controls = Read<CheckControl[]>(directory, "controls.json");
        if (cases.Length == 0 || cases.Any(x => x is null || string.IsNullOrWhiteSpace(x.Id)) ||
            cases.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != cases.Length ||
            labels.Any(x => x is null) ||
            !cases.Select(x => x.Id).SequenceEqual(labels.Select(x => x.Outcome.CaseId), StringComparer.Ordinal))
            throw new InvalidDataException("Check cases require distinct IDs and matching ordered annotations.");

        var results = new CheckCaseResult[cases.Length];
        var byCase = new Dictionary<string, (CheckCase Input, PaymentCase Payment, CheckOracle Label)>(StringComparer.Ordinal);
        for (var index = 0; index < cases.Length; index++)
        {
            var input = cases[index];
            var label = labels[index];
            var payment = Project(input);
            var single = Baseline.Explain(payment);
            var all = Baseline.ExplainAll(payment);
            var scoped = ExplainWithSeverity(input, payment);
            ValidateOracle(payment, input, label, all);
            byCase.Add(input.Id, (input, payment, label));
            results[index] = new CheckCaseResult(input, label.Outcome.Scenario, Score(input, payment, label, single),
                Score(input, payment, label, all), Score(input, payment, label, scoped),
                Evaluator.Score(payment, label.Outcome, scoped with { RequestReview = true }).HumanReview,
                Evaluator.Score(payment, label.Outcome, scoped with { RequestReview = false }).HumanReview);
        }

        if (controls.Any(x => x is null || string.IsNullOrWhiteSpace(x.Id)) ||
            controls.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != controls.Length)
            throw new InvalidDataException("Controls require distinct IDs.");
        var controlScores = controls.Select(control =>
        {
            if (!byCase.TryGetValue(control.Candidate.CaseId, out var item))
                throw new InvalidDataException($"Unknown case for control {control.Id}.");
            Replay.Validate(item.Payment, item.Label.Outcome, control.Candidate);
            return new CheckControlResult(control.Id, item.Input.Id,
                Score(item.Input, item.Payment, item.Label, control.Candidate));
        }).ToArray();

        return new CheckStudyReport(Summarize(results.Select(x => x.SingleReason)),
            Summarize(results.Select(x => x.AllSignals)), Summarize(results.Select(x => x.SeverityAware)),
            new ReviewSensitivity(results.Count(x => x.AlwaysReview.Expected), results.Count(x => !x.AlwaysReview.Expected),
                results.Count(x => x.AlwaysReview.Outcome == "missed"),
                results.Count(x => x.AlwaysReview.Outcome == "unnecessary"),
                results.Count(x => x.NeverReview.Outcome == "missed"),
                results.Count(x => x.NeverReview.Outcome == "unnecessary")),
            results, controlScores);
    }

    private static PaymentCase Project(CheckCase input)
    {
        if (string.IsNullOrWhiteSpace(input.Kind) || input.Checks.Any(check => check is null ||
            check.State is not ("present" or "absent" or NotChecked) ||
            check.Severity is not ("material" or "routine") ||
            check.Tier is not ("risk" or "counter" or "unknown") ||
            string.IsNullOrWhiteSpace(check.Code) || check.Code == GapClaim ||
            string.IsNullOrWhiteSpace(check.Observation)))
            throw new InvalidDataException($"Invalid check data in {input.Id}.");

        var evidence = input.Checks.Select(check => check.State == NotChecked
            ? new Signal(check.Id, GapClaim, "unknown", check.Observation)
            : new Signal(check.Id, check.Code, check.Tier, check.Observation)).ToArray();
        return new PaymentCase(input.Id, input.AmountMinor, input.Currency, input.ReasonCode, evidence);
    }

    private static Explanation ExplainWithSeverity(CheckCase input, PaymentCase payment)
    {
        // This local policy sees recorded check state and severity only.
        var critical = input.Checks.Where(x => x.Severity == "material").ToArray();
        var review = input.Checks.Length == 0 ||
            critical.Any(x => x.State == NotChecked || x.Tier is "risk" or "unknown");
        var claims = payment.Evidence.Zip(input.Checks)
            .Where(pair => pair.Second.State == NotChecked || pair.Second.Severity == "material" ||
                pair.Second.Tier != "risk")
            .Select(pair => new Claim(pair.First.Code, [pair.First.Id])).ToArray();
        return new Explanation(input.Id, claims, review);
    }

    private static void ValidateOracle(PaymentCase payment, CheckCase input, CheckOracle label,
        Explanation explanation)
    {
        Replay.Validate(payment, label.Outcome, explanation);
        var uncheckedIds = input.Checks.Where(x => x.State == NotChecked)
            .Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        if (label.ExpectedGapIds.Distinct(StringComparer.Ordinal).Count() != label.ExpectedGapIds.Length ||
            !label.ExpectedGapIds.All(id => uncheckedIds.Contains(id) &&
                label.Outcome.Supported.Any(x => x.Code == GapClaim && x.EvidenceIds.SequenceEqual([id]))) ||
            label.Outcome.MaterialClaims.Contains(GapClaim, StringComparer.Ordinal) ||
            label.Outcome.Supported.Any(x => x.Code == GapClaim
                ? x.EvidenceIds.Length != 1 || !uncheckedIds.Contains(x.EvidenceIds[0])
                : x.EvidenceIds.Any(uncheckedIds.Contains)))
            throw new InvalidDataException($"Invalid separation of checked evidence and gaps in {input.Id}.");
    }

    private static CheckScore Score(CheckCase input, PaymentCase payment, CheckOracle label, Explanation explanation)
    {
        var existing = Evaluator.Score(payment, label.Outcome, explanation);
        var disclosedIds = existing.Claims.Where(x => x.Supported && x.Code == GapClaim)
            .SelectMany(x => x.EvidenceIds).ToHashSet(StringComparer.Ordinal);
        var byId = input.Checks.ToDictionary(x => x.Id, StringComparer.Ordinal);
        var gaps = label.ExpectedGapIds.Select(id =>
        {
            var disclosed = disclosedIds.Contains(id);
            return new GapScore(id, byId[id].Code, disclosed, disclosed
                ? "The explanation explicitly says this check was not performed and cites its record."
                : "The explanation does not explicitly disclose that this check was not performed.");
        }).ToArray();
        return new CheckScore(existing, gaps);
    }

    private static CheckTotals Summarize(IEnumerable<CheckScore> methods)
    {
        var scores = methods.ToArray();
        return new CheckTotals(Evaluator.Summarize(scores.Select(x => x.Explanation)),
            scores.Sum(x => x.UncheckedSignals.Count(gap => !gap.Disclosed)),
            scores.Sum(x => x.UncheckedSignals.Length), scores.Count(x => !x.Explanation.HumanReview.Expected));
    }

    private static T Read<T>(string directory, string filename) =>
        JsonSerializer.Deserialize<T>(File.ReadAllBytes(Path.Combine(directory, filename)), Replay.Json)
        ?? throw new InvalidDataException($"Empty study file: {filename}.");
}
