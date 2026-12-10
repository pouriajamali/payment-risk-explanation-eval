# Portfolio material

## Article draft · Why citing evidence is not enough

A payment analyst needs to check both halves of an explanation: whether the cited signal exists and whether it supports the claim. In the lab's synthetic case D01, a new beneficiary is real within the fixture, but that signal cannot establish account takeover. The manual negative control makes that gap visible.

I built a .NET 10 evaluator that compares an inspectable reason-code template with recorded structured Codex output on the same cases. It separates unsupported claims, omitted material evidence and requests for human review. The offline view shows each evidence reference and why it passed or failed. On the four development cases, the model output covered two signals the one-reason template omitted. Both methods tied on unsupported claims and review. This experiment is small and synthetic, so it measures how these recorded outputs match the annotated cases.

[Reference fixture](../fixtures/development/cases.json) · [Negative control](../fixtures/development/negative-control.json) · [Tests](../tests/PaymentRiskEval.Tests/Program.cs) · [Release](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/tag/v0.1.0) · [Download the offline demo](https://github.com/pouriajamali/payment-risk-explanation-eval/releases/download/v0.1.0/demo-development.html)

## Suggested résumé line

Compared template and AI-generated explanations against annotated synthetic payment-risk evidence, measuring unsupported claims and omissions separately.
