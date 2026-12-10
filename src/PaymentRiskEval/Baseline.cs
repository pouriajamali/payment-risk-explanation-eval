namespace PaymentRiskEval;

public static class Baseline
{
    public static Explanation Explain(PaymentCase payment)
    {
        // Report only the reason-code match. The other evidence is still available to the review rule.
        var priority = payment.Evidence.FirstOrDefault(signal => signal.Code == payment.ReasonCode);
        Claim[] claims = priority is null ? [] : [new Claim(priority.Code, [priority.Id])];

        var tiers = payment.Evidence.Select(signal => signal.Tier).ToHashSet(StringComparer.Ordinal);
        var review = priority is null || tiers.Contains("unknown") ||
                     (tiers.Contains("risk") && tiers.Contains("counter"));
        return new Explanation(payment.Id, claims, review);
    }
}
