## Game Loop Integrity Rule

Never modify the order of:
- Initialize
- LoadContent
- Update
- Draw

Do not move logic between these methods unless required to fix a crash.

Timing-sensitive logic must remain unchanged.