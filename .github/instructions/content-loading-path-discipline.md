## Content Path Rule

Do not hardcode absolute file paths.

All assets must be loaded via ContentManager using relative asset names.

Example:
Content.Load<Texture2D>("Sprites/player")
NOT:
C:\project\assets\player.png