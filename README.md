# Payment Risk Explanation Eval

Can a payment operations analyst trace a risk explanation back to the signals on record? This synthetic .NET 10 lab compares a deterministic reason-code template with structured output captured from Codex. The same evidence and independent manual oracle are used for both methods.

[Release v0.1.0](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/tag/v0.1.0) · [Download source and evidence ZIP](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.1.0/payment-risk-explanation-eval-v0.1.0.zip) · [Download offline HTML demo](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.1.0/demo-development.html) · [Quickstart](docs/quickstart.md)

![Development replay showing conflicting payment signals, a template explanation that omits the recognized device, and the recorded Codex explanation with both citations.](assets/evaluation-preview.png)

## Development results

| Method | Cases | Unsupported claims | Material signals omitted | Missed review | Unnecessary review |
| --- | ---: | ---: | ---: | ---: | ---: |
| Reason-code template | 4 | 0 | 2 | 0 | 0 |
| Recorded Codex | 4 | 0 | 0 | 0 | 0 |

Both methods tied on unsupported claims and review. The recorded output covered two additional annotated signals on these development cases. The template intentionally surfaces one primary reason. This is a coverage comparison against a simple baseline on a small scripted corpus.

- **D01:** A separate negative control cites an existing observation and incorrectly claims confirmed account takeover. The evaluator flags the inference. The control is excluded from both method totals.
- **D02:** A new beneficiary and a previously seen device point in different directions. Both methods request review. The template omits the device signal.
- **D03:** Device history is missing. The oracle expects that uncertainty to be stated and asks for review.

[Development cases](fixtures/development/cases.json) · [Manual oracle](fixtures/development/oracle.json) · [Negative control](fixtures/development/negative-control.json) · [Executable checks](tests/PaymentRiskEval.Tests/Program.cs)

## Replay and scope

The [captured Codex response](fixtures/development/model-response.json) is scored locally and rendered from its structured claims. The [capture manifest](fixtures/development/capture.json) records the visible model identifier, reasoning effort and input hashes. Exact backend revision, latency and incremental cost were unmeasured. [Evaluation ADR](docs/adr-001-evaluator.md) · [Model provenance](docs/model-capture.md)

The lab evaluates explanations only. It uses synthetic observations and has no bank, customer, card-data or live decisioning integration. It makes no claim about fraud reduction, model reliability on real data or operational readiness.

## Feedback and attribution

Use [GitHub Issues](https://github.com/pouriajamali/payment-risk-explanation-eval/issues) for bugs, questions or proposed synthetic cases. Include the release and a synthetic reproduction. Report vulnerabilities through the [private reporting route](SECURITY.md).

Author and maintainer: **Pouria Jamali**. Original project material is [MIT-licensed](LICENSE). The [original planning diagram](assets/planned-evaluation.svg) is retained for context. Industry context: [European Payments Council, 2026 Payment Threats and Fraud Trends Report](https://www.europeanpaymentscouncil.eu/document-library/reports/2026-payment-threats-and-fraud-trends-report).
