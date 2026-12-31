# Terrarium Terraria

Read [DESIGN.md](DESIGN.md) before making changes. It records Vesite's decisions, the proposed implementation, and the test plan. Keep it current when decisions change. Distinguish verified behavior from design goals.

- Work in `terrarium-terraria`. The adjacent Shimmer Chest repository is a separate project.
- Use `Terrarium Terraria` as the display name, `TerrariumTerraria` as the internal mod name, and `Vesite` as the sole author.
- Vesite will write the Workshop description. Leave that copy to them.
- New worlds are enclosed when generated. An existing world changes only when a player runs `/addborder confirm`. Never retrofit a world on load. Use disposable worlds for tests.
- Keep the mod small. No configuration UI, craftable border items, or extra gameplay systems.
- Report which builds, game versions, worlds, and multiplayer scenarios were actually tested. Flag unverified compatibility.
