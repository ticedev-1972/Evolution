## Graphics Device Rule

GraphicsDevice must only be accessed after it is fully initialized by the framework.

If null or invalid:
- Fix initialization order
- Do not create custom GraphicsDevice instances
- Do not bypass framework lifecycle