---
name: save-checkpoint
description: Save the current checkpoint content to the latest checkpoint file. Create handoff, PRD, and issue documents for the next migration phase.
---

- Update the latest checkpoint content to docs/state/checkpoint-latest.md
- Use skill /handoff to update the handoff document in docs/state/handoff.md
- Use skill /to-prd to update the PRD document in docs/prd.md
- After docs/prd.md is created, use skill /to-issues and use docs/prd.md to update the issue document in docs/issues/prd-migration-ready-for-agent.md to create an issue for the migration task