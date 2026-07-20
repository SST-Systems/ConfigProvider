# ConfigProvider

## 1.0.0 - 20.07.2026

First public release under **SST Systems**.

Type-safe access to ScriptableObject configs. A `ConfigCollection` asset auto-collects all `Config` assets in the editor; `ConfigProvider` loads it on `Initialize()` (which you call yourself) and serves configs by type via `Get<T>()`. Standalone — no package dependencies.
