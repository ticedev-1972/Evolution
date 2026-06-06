# MonoGame Rules & References

When replacing XNA APIs, prefer MonoGame equivalents from:

https://docs.monogame.net/api/

Do not invent replacements if unsure. Verify against official MonoGame API.

## MonoGame Migration Constraint

During migration:
- Replace APIs one-to-one only
- Do not redesign rendering architecture
- Do not change coordinate systems or timing behavior
- Keep delta time handling identical to XNA unless required by API changes