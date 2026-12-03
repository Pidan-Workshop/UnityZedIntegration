# Changelog

## [0.4.0] - 2026-12-03

### 修复

- 先激活 Unity 项目工作区，再单独发送脚本跳转请求，保留指定行列。Smart 模式显式复用已有窗口。
- macOS 上使用 Zed 应用内的 CLI 打开项目和脚本。
- 以无 BOM 的 UTF-8 写入 `.zed/settings.json`，修复 Zed 加载项目设置时的解析错误。

## [0.3.0] - 2026-09-10

### 修复

- 已有解决方案时，脚本及 Console 跳转不再触发全量工程生成；普通脚本内容重导入提前跳过工程同步准备，保留结构变化同步和手动全量生成。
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
