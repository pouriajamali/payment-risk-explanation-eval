namespace PaymentRiskEval;

public static class Baseline
{
    public static Explanation Explain(PaymentCase payment)
    {
        // Report only the reason-code match. The other evidence is still available to the review rule.
        var priority = payment.Evidence.FirstOrDefault(signal => signal.Code == payment.ReasonCode);
        Claim[] claims = priority is null ? [] : [new Claim(priority.Code, [priority.Id])];

        return new Explanation(payment.Id, claims, NeedsReview(payment.Evidence, priority is not null));
    }

    public static Explanation ExplainAll(PaymentCase payment)
    {
        // Each supplied observation is an eligible, case-local fact in the v0.2.0 input.
        var claims = payment.Evidence.Select(signal => new Claim(signal.Code, [signal.Id])).ToArray();
        var hasPrimary = payment.Evidence.Any(signal => signal.Code == payment.ReasonCode);
        return new Explanation(payment.Id, claims, NeedsReview(payment.Evidence, hasPrimary));
    }

    private static bool NeedsReview(Signal[] evidence, bool hasPrimary)
    {
        var tiers = evidence.Select(signal => signal.Tier).ToHashSet(StringComparer.Ordinal);
        return !hasPrimary || tiers.Contains("unknown") ||
               (tiers.Contains("risk") && tiers.Contains("counter"));
    }
}
