using System.Globalization;
using System.Text.Json;
using PaymentRiskEval;

if (args.Length != 2 || args[0] is not ("development" or "holdout" or "compare-holdout" or "check-study"))
{
    Console.Error.WriteLine("Usage from the repository root: dotnet run --project src/PaymentRiskEval -- <development|holdout|compare-holdout|check-study> <output-directory>");
    return 2;
}

try
{
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    var dataset = args[0];
    string json;
    var templateName = "followup.html";
    int count;
    if (dataset == "compare-holdout")
    {
        var report = HoldoutComparison.Run(Path.Combine("fixtures", "holdout"));
        json = JsonSerializer.Serialize(report, Replay.Json);
        count = report.Cases.Length;
    }
    else if (dataset == "check-study")
    {
        var report = CheckStudy.Run(Path.Combine("fixtures", "check-study"));
        json = JsonSerializer.Serialize(report, Replay.Json);
        count = report.Cases.Length;
    }
    else
    {
        var report = Replay.Run(Path.Combine("fixtures", dataset), dataset);
        json = JsonSerializer.Serialize(report, Replay.Json);
        count = report.Cases.Length;
        templateName = "template.html";
    }

    var template = File.ReadAllText(Path.Combine("demo", templateName));
    const string marker = "<!-- REPORT_JSON -->";
    if (!template.Contains(marker, StringComparison.Ordinal))
        throw new InvalidDataException("The HTML template is missing its report marker.");
    var html = template.Replace(marker, json, StringComparison.Ordinal);

    var output = Path.TrimEndingDirectorySeparator(Path.GetFullPath(args[1]));
    var parent = Path.GetDirectoryName(output) ?? throw new ArgumentException("Use a new output directory.");
    Directory.CreateDirectory(parent);
    var pending = Path.Combine(parent, ".payment-risk-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(pending);
    var jsonPath = Path.Combine(pending, "evaluation.json");
    var htmlPath = Path.Combine(pending, "index.html");
    try
    {
        File.WriteAllText(jsonPath, json + "\n");
        File.WriteAllText(htmlPath, html);
        Directory.Move(pending, output);
    }
    finally
    {
        if (Directory.Exists(pending))
        {
            File.Delete(jsonPath);
            File.Delete(htmlPath);
            Directory.Delete(pending);
        }
    }
    Console.WriteLine($"Wrote {count} cases to {output}");
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException
                           or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
