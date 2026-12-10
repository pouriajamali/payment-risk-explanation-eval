# ADR 001 · Score structured claims against a manual oracle

**Status:** Accepted

Payment review explanations need traceable facts and operationally meaningful escalation. A phrase-matching score would conflate different wordings, while a model-as-judge would introduce another source of unmeasured variation.

Both methods emit the same structured schema: case ID, claim codes with evidence IDs, and a human-review request. The CLI accepts positive integer amounts in minor units up to 9,007,199,254,740,991 and three-letter uppercase currency codes. An independently authored oracle maps supported claims to allowed evidence-ID sets, names material claims and labels the expected review outcome. The evaluator never consults a method's generation rules.

- Score an unsupported claim when its evidence references are absent, repeated, unknown or the exact cited evidence set does not support that claim in the oracle.
- Score a material omission if no supported claim covers that required code. A wrong assertion may therefore create a support error and a coverage error.
- Compare the review request with the manual expectation, recording missed and unnecessary review separately.
- Keep the invalid-inference control out of method totals. It is an evaluator sanity check with a known failure.

The renderer expands structured claim codes to fixed English text. This keeps the displayed explanation identical to the scored structure. The experiment does not evaluate free-form model prose, model rationale, real risk, or the quality of a payment decision. The oracle and level labels are designed for this corpus. Review is advisory for a human analyst.
