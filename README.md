# Payment Risk Explanation Eval

**Status: Planned**

Can a payment operations analyst trace a risk explanation back to the signals on record? The proposed evaluation would compare a deterministic reason-code template with an optional AI-generated explanation on the same annotated synthetic payment cases.

![Planned evaluation flow for a beneficiary with no prior record and a previously seen device. Both signals feed the reason-code template and the optional AI explainer. An independent evaluator checks each output.](assets/planned-evaluation.svg)

## Proposed case: signals point in different directions

A synthetic transfer goes to a beneficiary absent from the account's recorded transfer history (**E1**). The device appears in earlier transfers (**E2**). The expected explanation cites both signals, describes the uncertainty and asks an analyst to review the case. Citing E1 to assert account takeover would be an unsupported inference.

| Planned fixture | What the evaluator should catch |
| --- | --- |
| Valid evidence, unsupported conclusion | The cited signal exists, but it does not establish the claim. |
| Conflicting signals | The explanation leaves out a material signal or fails to request human review. |
| Insufficient evidence | A missing observation is treated as a known fact or the explanation fails to request human review. |

## Planned evaluation

Both approaches would receive identical inputs and be assessed against the same annotations. The baseline would map reason codes to fixed text and evidence IDs. The optional AI output would provide an explanation with evidence IDs.

The independent evaluator would record three outcomes separately:

- **Claim support:** Does the cited evidence support what the explanation asserts?
- **Signal coverage:** Does the explanation surface every signal marked material for the case?
- **Human review:** Does the explanation request review when the case annotations call for it?

The comparison would report errors by category, including an outcome where the AI shows no improvement over the template.

The planned implementation targets **C# / .NET 10** with a local CLI, inspectable JSON and an HTML view of the same results. The scope is explanation quality on synthetic cases. Payment blocking, real customer labels and fraud-reduction claims are outside that scope.

## Feedback and contributions

Use [GitHub Issues](https://github.com/pouriajamali/payment-risk-explanation-eval/issues) for questions, documentation bugs or proposed synthetic cases. For a case proposal, include the synthetic signals and the explanation you expect. Keep personal data and security-sensitive details out of public issues.

## Attribution

Author and maintainer: **Pouria Jamali**. The diagram illustrates a synthetic case designed for this project. Industry context: [European Payments Council, 2026 Payment Threats and Fraud Trends Report](https://www.europeanpaymentscouncil.eu/document-library/reports/2026-payment-threats-and-fraud-trends-report).
