# Payment Risk Explanation Eval

Maintained by [Pouria Jamali](https://github.com/pouriajamali) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md)

Can a payment operations analyst trace a risk explanation back to the signals on record? This synthetic .NET 10 lab evaluates whether an explanation cites its evidence, covers material facts and signals when an analyst should review the case. The same independent annotations are used for every method on a given case.

[Release v0.3.0](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/tag/v0.3.0) · [Source ZIP](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.3.0/payment-risk-explanation-eval-v0.3.0-source.zip) · [Download offline check study](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.3.0/demo-check-study.html) · [Quickstart](docs/quickstart.md)

![Check-study case N02 compares the single-reason, all-qualifying-signals and severity-aware explanations. The missing device check is visible beside the completed evidence.](assets/check-study-preview.png)

## All qualifying signals on the frozen holdout

The new rule cites every supplied qualifying observation and uses the historical review rule. The explanation generator receives only the payment input. An independent oracle scores the output after generation. The historical six cases, ten material signal opportunities and recorded responses are pinned by their release hashes.

| Case | Single-reason omissions | All-signals omissions | Recorded-response omissions |
| --- | ---: | ---: | ---: |
| H01 | 1 | 0 | 0 |
| H02 | 1 | 0 | 0 |
| H03 | 1 | 0 | 0 |
| H04 | 0 | 0 | 0 |
| H05 | 2 | 0 | 0 |
| H06 | 0 | 0 | 0 |

Unsupported claims, missed review and unnecessary review were zero in every case for all three methods. The all-signals rule and recorded response tied on all four measures. The five historical omissions measure the difference against the single-reason template. [Frozen cases](fixtures/holdout/cases.json) · [Frozen offline comparison](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.3.0/demo-frozen-holdout.html)

## Independent synthetic check study

| Rule | Unsupported claims | Material omissions | Silent gaps | Missed review | Unnecessary review |
| --- | ---: | ---: | ---: | ---: | ---: |
| Single reason | 0 | 2 | 4 of 4 | 1 of 4 | 3 of 4 |
| All qualifying signals | 0 | 0 | 0 of 4 | 1 of 4 | 3 of 4 |
| Severity-aware | 0 | 0 | 0 of 4 | 0 of 4 | 0 of 4 |

A silent gap occurs when an expected **not checked** disclosure lacks a supported citation. It has its own count. A completed lookup with a negative result remains evidence. In N02, a control that cites both completed observations and skips the device check scores one silent gap and zero omissions. The reverse control scores zero silent gaps and two omissions. The scorecard also rejects an unsupported device-pass assertion and a takeover assertion from conflicting observations.

The eight cases include conflict, inadequate evidence, a missing required link, and routine fees, refunds, hold release and transfers between accounts of the same synthetic owner. With the severity-aware claims fixed, always requesting review generates four unnecessary reviews, and never requesting review misses four required reviews. The severity-aware rule uses the significance supplied with each check. Its result is scoped to these hand-annotated cases and synthetic policies. The new cases exercise deterministic rules. [Cases](fixtures/check-study/cases.json) · [Independent expectations](fixtures/check-study/oracle.json) · [Negative controls](fixtures/check-study/controls.json)

## Historical v0.2.0 results

[Release archive](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/tag/v0.2.0) · [Original offline holdout](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.2.0/demo-holdout.html)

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

The CLI produces JSON and a self-contained offline HTML view with the evidence, both explanations, and reasons for each score. Version v0.1.0 covers the development MVP. Version v0.2.0 adds a distinct holdout and verifies the exact recorded inputs and outputs during offline replay. Version v0.3.0 adds the pinned comparison and a separate check study.

The [holdout response](fixtures/holdout/model-response.json) was captured from Codex as structured claims. The [manifest](fixtures/holdout/capture.json) records the visible model identifier and reasoning effort. Exact backend revision, latency and incremental cost were unmeasured. [Evaluation ADR](docs/adr-001-evaluator.md) · [Model provenance](docs/model-capture.md) · [Case study](docs/promotion.md)

The lab evaluates explanation quality on synthetic cases. It has no bank, customer, card-data or live decisioning integration. The experiment does not support claims about fraud reduction or performance in production.

## Feedback and attribution

Use [GitHub Issues](https://github.com/pouriajamali/payment-risk-explanation-eval/issues) for bugs, questions or proposed synthetic cases. Include the release and a synthetic reproduction. Report security vulnerabilities through the [private reporting route](SECURITY.md).

Author and maintainer: **Pouria Jamali**. Original project material is [MIT-licensed](LICENSE). The [original planning diagram](assets/planned-evaluation.svg) is retained for context. Industry context: [European Payments Council, 2026 Payment Threats and Fraud Trends Report](https://www.europeanpaymentscouncil.eu/document-library/reports/2026-payment-threats-and-fraud-trends-report).
