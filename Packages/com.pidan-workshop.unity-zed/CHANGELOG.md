# Changelog

## [0.2.0] - 2026-09-10

### 修复

- Smart 模式不再通过 CLI 进程记录猜测项目是否打开，移除首次跳转的 `--new --wait`，避免手动打开项目或 Unity 重编译后从 Console 跳转时强制新建窗口。
- 项目匹配交给 Zed 自身处理，保留文件行列定位及另外两种显式窗口模式，并同步设置提示和使用说明。

## [0.1.3] - 2026-07-09

### Added

- Configurable Zed window behavior with Smart, Reuse Current Window, and Always New Workspace modes

## [0.1.1] - 2026-07-05

### Added

- External Tools UI for Visual Studio Editor project generation flags and project file regeneration
- Project Settings page for Zed executable detection, file routing extensions, and Project Panel setup
- Project Settings actions for generating `.zed/settings.json` and Unity folder `.gitignore` entries for Zed Project Panel filtering

### Changed

- Move Zed executable configuration from a dedicated Preferences page into Project Settings
- Route only configured source file extensions to Zed instead of all Unity assets
- Remove custom additional CLI arguments from the Zed launch path

## [0.1.0] - 2026-07-05

### Added

- Initial package scaffold
- `Unity.Zed.Editor` assembly definition
- `com.unity.ide.visualstudio` dependency for C# project generation
- Zed executable auto-detection on Windows, macOS, and Linux
- External Tools integration with IExternalCodeEditor
- .sln/.csproj generation via Visual Studio Editor bridge
- Double-click script opens file at correct line/column in Zed
