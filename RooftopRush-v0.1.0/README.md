# 夜班送达 · RooftopRush

一款原创 3D 无限跑酷手机小游戏 demo。玩家是深夜送夜宵的跑腿少年，穿过老城区屋顶，在汤凉之前送达最后一单。

**版本：v0.1.0（2026 增强版）** · 引擎：团结引擎 / Unity 2022.3.62t20 · 平台：Android / Web

## 玩法与操作

- 手机：左右滑动换道，上滑跳跃，下滑滑铲
- 键盘：`A/D` 或 `←/→` 换道，`空格/W/↑` 跳跃，`S/↓` 滑铲
- 障碍：低栏（跳过）、高杆（滑铲）、水塔与晾衣绳（换道）
- 收集：小费硬币、保温箱护盾、磁吸道具
- 计分：距离 + 小费 × 连击倍率；结算显示本地 Top 5 排行榜

## 2026 增强内容

参考 2026 年 3D 小游戏趋势（混合休闲成长、连击策略、视觉表现、短局重玩）加入：

- **连击倍率**：连续拾取小费提升倍率，最高 x5，碰撞后清零
- **磁吸道具**：6 秒内自动收集附近车道的小费
- **粒子特效**：拾取、碰撞时生成程序化粒子
- **镜头震动与动态 FOV**：碰撞反馈与速度感增强
- **主题色彩变化**：每 350 米切换夜景色调（深蓝 / 暖紫 / 青绿）
- **本地排行榜**：Top 5 成绩持久化保存
- **程序化美术与音乐**：全部几何体与音频由代码生成，无外部素材依赖

## 目录结构

```
Assets/Scripts/    游戏逻辑（9 个 C# 脚本）
Assets/Editor/     BuildAndroid.cs / BuildWebGL.cs（批处理构建入口）
Assets/Scenes/     示例场景
ProjectSettings/   项目设置
Packages/          包依赖清单
Builds/            RooftopRush.apk（增强版构建产物）
WebDemo/           index.html（HTML5 Canvas 伪 3D 网页试玩版）
```

## 自行构建

1. 用团结引擎打开本目录（需 Android Build Support + SDK/NDK/JDK）。
2. 批处理构建：
   ```
   Tuanjie.exe -batchmode -quit -projectPath <本目录> -executeMethod BuildAndroid.Build
   ```
3. 注意：Android 工具要求项目路径不含中文；若在中文路径下构建，请复制到纯 ASCII 路径。
4. NDK 偏好键为 `AndroidNdkRootR23B`，需指向 NDK r23b 目录。

## 许可

MIT License —— 可自由用于学习、改造与商业项目，详见 `LICENSE`。
