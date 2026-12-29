using System.Security.Cryptography;
using System.Text.Json;

namespace PaymentRiskEval;

public static class Replay
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Web)
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    };

    public static EvaluationReport Run(string directory, string dataset,
        Func<PaymentCase, Explanation>? baseline = null)
    {
        baseline ??= Baseline.Explain;
        var inputs = File.ReadAllBytes(Path.Combine(directory, "cases.json"));
        var labels = File.ReadAllBytes(Path.Combine(directory, "oracle.json"));
        var prompt = File.ReadAllBytes(Path.Combine(directory, "model-prompt.txt"));
        var responses = File.ReadAllBytes(Path.Combine(directory, "model-response.json"));
        var capture = Read<Capture>(File.ReadAllBytes(Path.Combine(directory, "capture.json")));
        CheckHash(inputs, capture.InputSha256, "cases.json");
        CheckHash(labels, capture.OracleSha256, "oracle.json");
        CheckHash(prompt, capture.PromptSha256, "model-prompt.txt");
        CheckHash(responses, capture.ResponseSha256, "model-response.json");

        var cases = Read<PaymentCase[]>(inputs);
        var annotations = Read<Oracle[]>(labels);
        var candidate = Read<Explanation[]>(responses);
        if (cases.Length == 0 || cases.Any(x => x is null || string.IsNullOrWhiteSpace(x.Id)) ||
            cases.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != cases.Length)
            throw new InvalidDataException("Dataset must contain distinct, nonempty case IDs.");

        var ids = cases.Select(x => x.Id);
        if (annotations.Any(x => x is null) || candidate.Any(x => x is null) ||
            !ids.SequenceEqual(annotations.Select(x => x.CaseId), StringComparer.Ordinal) ||
            !ids.SequenceEqual(candidate.Select(x => x.CaseId), StringComparer.Ordinal))
            throw new InvalidDataException("Each input requires one ordered oracle and one recorded model response.");

        var controlPath = Path.Combine(directory, "negative-control.json");
        var control = File.Exists(controlPath) ? Read<Explanation>(File.ReadAllBytes(controlPath)) : null;
        if (control is not null && (!cases.Any(x => x.Id == control.CaseId) || HasInvalidClaims(control)))
            throw new InvalidDataException("The negative control has invalid claims or does not match an input case.");

        var scores = new CaseScore[cases.Length];
        for (var index = 0; index < cases.Length; index++)
        {
            var payment = cases[index];
            var oracle = annotations[index];
            Validate(payment, oracle, candidate[index]);
            scores[index] = new CaseScore(payment, oracle.Scenario,
                Evaluator.Score(payment, oracle, baseline(payment)),
                Evaluator.Score(payment, oracle, candidate[index]),
                payment.Id == control?.CaseId ? Evaluator.Score(payment, oracle, control) : null);
        }

        return new EvaluationReport(dataset, capture, Evaluator.Summarize(scores.Select(x => x.Baseline)),
            Evaluator.Summarize(scores.Select(x => x.Model)), scores);
    }

    internal static void Validate(PaymentCase payment, Oracle oracle, Explanation model)
    {
        if (payment.AmountMinor is <= 0 or > 9_007_199_254_740_991L || payment.Currency.Length != 3 ||
            !payment.Currency.All(c => c is >= 'A' and <= 'Z') || string.IsNullOrWhiteSpace(payment.ReasonCode))
            throw new InvalidDataException($"Invalid amount, currency or reason code in {payment.Id}.");
        if (payment.Evidence.Any(x => x is null || string.IsNullOrWhiteSpace(x.Id) ||
            string.IsNullOrWhiteSpace(x.Code) || string.IsNullOrWhiteSpace(x.Observation) ||
            x.Tier is not ("risk" or "counter" or "unknown")))
            throw new InvalidDataException($"Invalid evidence in {payment.Id}.");
        var evidenceIds = payment.Evidence.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        if (evidenceIds.Count != payment.Evidence.Length ||
            oracle.Supported.Any(x => x is null || x.EvidenceIds.Length == 0 ||
                x.EvidenceIds.Distinct(StringComparer.Ordinal).Count() != x.EvidenceIds.Length ||
                !x.EvidenceIds.All(evidenceIds.Contains)) ||
            oracle.MaterialClaims.Distinct(StringComparer.Ordinal).Count() != oracle.MaterialClaims.Length ||
            oracle.MaterialClaims.Any(code => !oracle.Supported.Any(x => x.Code == code)) ||
            HasInvalidClaims(model))
            throw new InvalidDataException($"Invalid annotations or claims in {payment.Id}.");
    }

    private static bool HasInvalidClaims(Explanation explanation) => explanation.Claims.Any(x =>
        x is null || string.IsNullOrWhiteSpace(x.Code) || x.EvidenceIds.Any(id => id is null));

    private static T Read<T>(byte[] bytes) => JsonSerializer.Deserialize<T>(bytes, Json)
        ?? throw new InvalidDataException($"Null JSON payload for {typeof(T).Name}.");

    private static void CheckHash(byte[] bytes, string expected, string file)
    {
        if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Capture manifest hash mismatch for {file}.");
    }
}
