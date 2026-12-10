namespace PaymentRiskEval;

public sealed record Signal(string Id, string Code, string Tier, string Observation);
public sealed record PaymentCase(string Id, long AmountMinor, string Currency, string ReasonCode, Signal[] Evidence);
public sealed record Claim(string Code, string[] EvidenceIds);
public sealed record Explanation(string CaseId, Claim[] Claims, bool RequestReview);
public sealed record Oracle(string CaseId, string Scenario, Claim[] Supported, string[] MaterialClaims,
    bool ReviewRequired, string ReviewReason);
public sealed record Capture(string Model, string CaptureMethod, string ReasoningEffort, string? ModelRevision,
    double? ElapsedSeconds, decimal? IncrementalCost, string InputSha256, string OracleSha256,
    string PromptSha256, string ResponseSha256);
public sealed record ClaimScore(string Code, string Text, string[] EvidenceIds, bool Supported, string Reason);
public sealed record SignalScore(string Code, string Text, bool Covered, string Reason);
public sealed record ReviewScore(bool Requested, bool Expected, string Outcome, string Reason);
public sealed record MethodScore(ClaimScore[] Claims, SignalScore[] MaterialSignals, ReviewScore HumanReview);
public sealed record CaseScore(PaymentCase Payment, string Scenario, MethodScore Baseline, MethodScore Model,
    MethodScore? NegativeControl);
public sealed record Totals(int Cases, int UnsupportedClaims, int MaterialSignalsOmitted,
    int MissedHumanReview, int UnnecessaryHumanReview);
public sealed record EvaluationReport(string Dataset, Capture Capture, Totals Baseline, Totals Model, CaseScore[] Cases);
