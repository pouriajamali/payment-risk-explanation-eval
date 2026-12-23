# Payment Risk Explanation Eval

Maintained by [Pouria Jamali](https://github.com/pouriajamali) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md)

Can a payment operations analyst trace a risk explanation back to the signals on record? This synthetic .NET 10 lab compares a deterministic reason-code template with structured output captured from Codex. Both methods see the same evidence and are scored against the same independent manual oracle.

[Release v0.2.0](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/tag/v0.2.0) · [Download source and evidence ZIP](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.2.0/payment-risk-explanation-eval-v0.2.0.zip) · [Download offline holdout demo](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.2.0/demo-holdout.html) · [Quickstart](docs/quickstart.md)

![Holdout case H02 in the offline replay. The template omits the known beneficiary and the recorded Codex output cites it. Both request human review.](assets/holdout-preview.png)

## Observed results

| Split | Method | Cases | Unsupported claims | Material signals omitted | Missed review | Unnecessary review |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Development | Reason-code template | 4 | 0 | 2 of 6 | 0 | 0 |
| Development | Recorded Codex | 4 | 0 | 0 of 6 | 0 | 0 |
| Holdout | Reason-code template | 6 | 0 | 5 of 10 | 0 | 0 |
| Holdout | Recorded Codex | 6 | 0 | 0 of 10 | 0 | 0 |

The recorded output covered five more material signals on the six held-out cases. Both methods tied on unsupported claims and review. The template intentionally surfaces one primary reason. Each material claim in this holdout maps directly to a coded observation. A rule that restated all such observations could match the coverage. The result measures these recorded outputs against the one-reason template.

- **D01:** A separate negative control cites an existing signal and falsely claims confirmed account takeover. The evaluator records one unsupported claim and one material omission. The control is excluded from both method totals.
- **D02:** A new beneficiary and a previously seen device point in different directions. Both methods request review. The template omits the device signal.
- **D03:** Device history is missing. Both methods state the gap and request review.
- **H06:** With zero recorded signals, both methods emit no factual claim and request review.

[Development fixtures](fixtures/development/cases.json) · [Holdout fixtures](fixtures/holdout/cases.json) · [Holdout oracle](fixtures/holdout/oracle.json) · [Executable checks](tests/PaymentRiskEval.Tests/Program.cs)

## Replay and scope

The CLI produces JSON and a self-contained offline HTML view with the evidence, both explanations, and reasons for each score. Version v0.1.0 covers the development MVP. Version v0.2.0 adds a distinct holdout and verifies the exact recorded inputs and outputs during offline replay.

The [holdout response](fixtures/holdout/model-response.json) was captured from Codex as structured claims. The [manifest](fixtures/holdout/capture.json) records the visible model identifier and reasoning effort. Exact backend revision, latency and incremental cost were unmeasured. [Evaluation ADR](docs/adr-001-evaluator.md) · [Model provenance](docs/model-capture.md) · [Case study](docs/promotion.md)

The lab evaluates explanation quality on synthetic cases. It has no bank, customer, card-data or live decisioning integration. The experiment does not support claims about fraud reduction or performance in production.

## Feedback and attribution

Use [GitHub Issues](https://github.com/pouriajamali/payment-risk-explanation-eval/issues) for bugs, questions or proposed synthetic cases. Include the release and a synthetic reproduction. Report security vulnerabilities through the [private reporting route](SECURITY.md).

Author and maintainer: **Pouria Jamali**. Original project material is [MIT-licensed](LICENSE). The [original planning diagram](assets/planned-evaluation.svg) is retained for context. Industry context: [European Payments Council, 2026 Payment Threats and Fraud Trends Report](https://www.europeanpaymentscouncil.eu/document-library/reports/2026-payment-threats-and-fraud-trends-report).
