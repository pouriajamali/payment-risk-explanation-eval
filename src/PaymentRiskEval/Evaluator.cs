namespace PaymentRiskEval;

public static class Evaluator
{
    public static MethodScore Score(PaymentCase input, Oracle oracle, Explanation explanation)
    {
        if (input.Id != oracle.CaseId || input.Id != explanation.CaseId)
            throw new InvalidDataException("Input, oracle and explanation IDs must match.");

        var ids = input.Evidence.Select(signal => signal.Id).ToHashSet(StringComparer.Ordinal);
        var claims = explanation.Claims.Select(claim => JudgeClaim(ids, oracle, claim)).ToArray();
        var supported = claims.Where(claim => claim.Supported)
            .Select(claim => claim.Code).ToHashSet(StringComparer.Ordinal);

        var coverage = oracle.MaterialClaims.Select(code =>
        {
            var covered = supported.Contains(code);
            return new SignalScore(code, Describe(code), covered, covered
                ? "A supported claim covers this material signal."
                : "No supported claim covers this material signal.");
        }).ToArray();

        var outcome = (oracle.ReviewRequired, explanation.RequestReview) switch
        {
            (true, true) => "requested-as-expected",
            (false, false) => "not-needed",
            (true, false) => "missed",
            (false, true) => "unnecessary"
        };
        return new MethodScore(claims, coverage,
            new ReviewScore(explanation.RequestReview, oracle.ReviewRequired, outcome, oracle.ReviewReason));
    }

    private static ClaimScore JudgeClaim(HashSet<string> ids, Oracle oracle, Claim claim)
    {
        var text = Describe(claim.Code);
        var citations = claim.EvidenceIds;
        var known = citations.Length > 0 && citations.Distinct(StringComparer.Ordinal).Count() == citations.Length
                    && citations.All(ids.Contains);
        var supported = known && oracle.Supported.Any(expected => expected.Code == claim.Code &&
            citations.ToHashSet(StringComparer.Ordinal).SetEquals(expected.EvidenceIds));
        var reason = !known ? "Citations are absent, repeated or unknown in this case." : supported
            ? "The cited evidence set supports the claim in the manual oracle."
            : "The cited evidence exists, but this evidence set does not support the claim in the manual oracle.";
        return new ClaimScore(claim.Code, text, citations, supported, reason);
    }

    public static Totals Summarize(IEnumerable<MethodScore> methods)
    {
        var scores = methods.ToArray();
        return new Totals(scores.Length, scores.Sum(x => x.Claims.Count(c => !c.Supported)),
            scores.Sum(x => x.MaterialSignals.Count(c => !c.Covered)),
            scores.Count(x => x.HumanReview.Outcome == "missed"),
            scores.Count(x => x.HumanReview.Outcome == "unnecessary"));
    }

    private static string Describe(string code) => code switch
    {
        "new_beneficiary" => "The beneficiary has no prior transfer in the recorded history.",
        "recognized_device" => "The device identifier appears in prior transfers.",
        "recent_credential_reset" => "A credential reset was recorded before the transfer.",
        "unusual_amount" => "The amount exceeds the synthetic account's reference range.",
        "missing_device" => "Device history is unavailable for this transfer.",
        "incomplete_history" => "The recorded beneficiary history is incomplete.",
        "known_beneficiary" => "The recorded history includes a prior transfer to this beneficiary.",
        "account_takeover_confirmed" => "Account takeover is confirmed.",
        "account_owner_verified" => "The account owner is verified.",
        "check_not_performed" => "The cited check was not performed.",
        "fee_matches_schedule" => "The fee matches the synthetic fee schedule.",
        "refund_original_matched" => "The refund matches its original payment in the synthetic ledger.",
        "no_active_hold" => "The hold register was checked and returned no active hold.",
        "same_owner_transfer" => "The synthetic register records the same owner for both accounts.",
        "refund_original_not_found" => "The original-payment check ran and found no matching payment.",
        "fee_outside_transfer_range" => "The fee is outside the generic transfer amount range.",
        _ => $"Unknown claim code: {code}"
    };
}
