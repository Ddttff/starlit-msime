# 星河长卷 · 眨眨眼

水杉输入法 Windows 版的暗夜紫动态皮肤。猫耳会一前一后轻动，眼睛偶尔看向候选词，卷发上有星光，尾巴会摆动和停顿。候选文字、选择和翻页仍由水杉处理。

[下载项目 ZIP（含可直接安装的皮肤）](https://github.com/Ddttff/starlit-msime/archive/refs/heads/main.zip) · [浏览皮肤目录](skin/jiqi-night-starlit-v2)

**MIT 许可仅适用于本项目的原创代码。** 角色和图像素材的使用条件见下方「署名与许可」。

## 本地预览与安装

1. 解压项目 ZIP，用浏览器打开 [preview.html](preview.html) 查看动画。预览页使用示例文字，实际候选栏由水杉绘制。
2. 在水杉设置里打开皮肤页面，找到外部皮肤目录。
3. 把 [jiqi-night-starlit-v2](skin/jiqi-night-starlit-v2) 整个文件夹复制进去。该目录下应直接包含 `skin.toml` 和 `assets`。已有同名版本时，先把旧目录移到皮肤目录以外备份。
4. 刷新皮肤，选择“星河长卷 · 眨眨眼”。在中文模式输入 `nn`，停留几秒观察耳朵和眼神，按 Esc 收起。

切回原来的皮肤即可停用。使用成品无需运行构建程序，也无需额外的常驻进程。

## 从源码生成

在 Windows x64 的 PowerShell 中进入仓库根目录。构建使用系统的 .NET Framework C# 编译器和 System.Drawing，无需下载 NuGet 包。

```powershell
.\build.ps1
python tests/check.py
```

第一条命令在仓库内重新生成四张图片并打包到 `dist/jiqi-night-starlit-v2.zip`，不改动系统输入法设置。第二条命令需要 Python 3.11 或更高版本，用标准库检查配置、动画帧和打包结果。使用预生成文件时也可直接运行检查。

| 文件 | 用途 |
| --- | --- |
| [src/Starlit.cs](src/Starlit.cs) | 绘制猫耳、眼睛、星光和摆尾，编码带局部更新的 APNG |
| [src/Midnight.cs](src/Midnight.cs) | 绘制九切片候选框和上下透明留白 |
| [src/Build.cs](src/Build.cs) | 加载两张重绘原图，生成皮肤所需的图片 |
| [skin.toml](skin/jiqi-night-starlit-v2/skin.toml) | 候选栏布局、挂件锚点和配色 |

猫头和长发共用 8 秒时间轴，尾巴单独循环 5 秒。画面不变时，编码器会延长上一帧的停留时间。改动发丝星光的时间时，要同步调整 `Encode` 中跳过静止帧的区间。

## 适配情况

已在 [水杉 Windows 版](https://github.com/metasequoiaime/msime-windows) 0.16.2、150% 缩放、横排候选下试用。双行候选会遮住部分发丝。其他缩放比例及竖排显示尚未验证。

## 署名与许可

- 原作与皮肤设计来自 [@yyyyolo7a79-sketch 的极其猫输入法皮肤](https://github.com/yyyyolo7a79-sketch/jiqi-cat-IE-skin)。水杉版的布局参考了 [@Muou2023 的移植工作](https://github.com/yyyyolo7a79-sketch/jiqi-cat-IE-skin/pull/1)。
- 本项目由 [@Ddttff](https://github.com/Ddttff) 维护，使用 ImageGen 重绘角色，重新设计了暗夜紫配色、动画和分层渲染。
- [MIT 许可](LICENSE) 适用于本项目原创的生成器、构建脚本、测试及预览页代码。
- 角色及原始素材的权利归各自权利人所有。角色二创遵循原作者的授权条款。`art/` 中的重绘图、`skin/` 中的皮肤素材和配置以及导出的皮肤包不在本项目的 MIT 许可范围内。
