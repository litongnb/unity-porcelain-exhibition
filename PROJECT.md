# 青花瓷文化展览馆 — Unity 项目完整文档

## 项目概要

- **项目名称**：青花瓷文化展览馆体验
- **引擎版本**：Unity 5.3.4f1
- **平台**：PC Standalone
- **作者**：李彤（202210626）
- **主题**：非遗龙泉青瓷 + 青花瓷文化展览

---

## 场景结构

```
场景 01（Main Menu / 主菜单）
  - Canvas（UI 菜单：标题 + 开始参观按钮 + 退出按钮）
  - GameManager（挂 SceneController 脚本）
  - 展示性 3D 场景元素

场景 02（3D Exhibition Hall / 展馆）
  - Player（第一人称角色，挂 Player 脚本）
  - Mural 1~12（12 个展柜，每个挂 LiftUpTarget 脚本）
  - GameManager（挂 SceneController）
  - 碰撞墙、灯光、天空盒等
```

---

## 脚本清单

| 脚本 | 挂载位置 | 功能 |
|------|---------|------|
| `Player.cs` | 场景02 Player 物体 | WASD移动 + 鼠标视角 + 光标锁定 + M键音乐开关 |
| `LiftUpTarget.cs` | 12个展柜 Mural 1~12 | 点击交互 + 展品升降 + 玻璃滑动 + 悬停放大 + 自动内容分配 |
| `DialogueUI.cs` | 自动创建（单例） | 对话面板（Canvas+文字+按钮全部C#生成） + 翻页 + 淡入动画 |
| `ExhibitDatabase.cs` | 静态类（不挂载） | 12套展品内容数据库 |
| `SceneController.cs` | GameManager | ChangeScene(1) / QuitGame() |
| `simhei.ttf` | Assets/Resources/ | 中文字体文件（黑体 9.7MB） |

---

## 交互功能详细说明

### 1. 第一人称漫游（Player.cs）
- WASD 键移动（Transform.Translate，世界坐标）
- 鼠标旋转视角（Mouse X 水平 + Mouse Y 垂直）
- 垂直角度 Clamp 在 ±80°，防止镜头翻转
- 光标锁定在屏幕中央（Cursor.lockState = Locked）
- 对话打开时自动解锁光标（让玩家能点 UI 按钮）
- M 键开关全局音频（AudioListener.pause）

### 2. 悬停放大（LiftUpTarget.cs）
- 每帧从摄像机发 Physics.Raycast
- 打到展品或其子物体 → transform.localScale 平滑 Lerp 到 1.15 倍
- 未命中 → 平滑恢复到 1.0 倍
- 对话打开或动画中不检测悬停

### 3. 点击交互（LiftUpTarget.cs）
完整流程：
```
点击展品
  → 展品升起 0.75m（Lerp 移动 1 秒）
  → 玻璃罩向上滑动 0.6m（并行协程）
  → 弹出对话面板（DialogueUI.Instance.ShowDialogue）
  → while(DialogueUI.IsOpen) yield return null; // 等待
  → 玩家关闭对话
  → 展品降回原位
  → 玻璃罩滑回原位
```

### 4. 玻璃罩滑动（LiftUpTarget.cs）
- 玻璃是展柜的子物体（Transform.Find("Glass")）
- 打开：localPosition 向上平移 glassSlideDistance（0.6m）
- 关闭：localPosition 恢复到 glassOriginalLocalPos
- 使用 Mathf.SmoothStep 缓动

### 5. 对话面板（DialogueUI.cs）
- 懒加载单例模式：首次访问 DialogueUI.Instance 时自动创建
- 全部 UI 用 C# new GameObject + AddComponent 动态生成：
  - Canvas（ScreenSpaceOverlay, 1920x1080 参考分辨率）
  - 全屏半透明遮罩背景
  - 面板（780x640，白瓷色背景，青花蓝边框）
  - 展品图片占位区（120px）
  - 标题（深蓝 32px）
  - 描述文字（深灰 22px，1.4 倍行距，点击翻页）
  - 页码圆点（● ○ ○）
  - 提示文字
  - 上一步/关闭按钮

### 6. 淡入动画（DialogueUI.cs - FadeIn/FadeOut）
- CanvasGroup.alpha 0→1（0.35 秒）
- 面板 scale 0.9→1.0 同步过渡
- 使用 Mathf.SmoothStep 缓动

### 7. 翻页动画（DialogueUI.cs - PageTransition）
- 文字淡出（0.15 秒）
- 刷新内容
- 文字淡入（0.2 秒）

### 8. 翻页交互
- 点击面板空白区域 → 下一页/关闭
- 点击描述文字 → 下一页/关闭
- ← 方向键 / A 键 → 上一页
- → 方向键 / D 键 → 下一页
- 上一步按钮 → 上一页
- 关闭按钮 / Esc → 关闭对话
- 最后一页点击 → 自动关闭

### 9. 中文字体加载
优先级：
1. Resources.Load<Font>("simhei") ← 项目内黑体字体
2. Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 64)
3. Font.CreateDynamicFontFromOSFont("SimHei", 48)
4. Font.CreateDynamicFontFromOSFont("SimSun", 48)
5. Arial（Unity 内置，可能无中文）

### 10. 12 套展品内容（ExhibitDatabase.cs）
静态数据类，每个展品包含 name 和 pages[]：
1. 青花瓷 — 瓷国之魂（3页）
2. 元青花 — 草原与瓷器（2页）
3. 明青花 — 盛世风华（2页）
4. 清青花 — 巅峰之技（2页）
5. 龙泉青瓷 — 千峰翠色（2页）
6. 龙泉窑 — 千年窑火（2页）
7. 青花与青瓷 — 双璧同辉（2页）
8. 青花纹饰 — 白地蓝花（2页）
9. 器型之美 — 千姿百态（1页）
10. 景德镇 — 千年瓷都（1页）
11. 非遗传承 — 匠心不灭（1页）
12. 走向世界 — 海上丝路（1页）

### 11. 自动内容分配（LiftUpTarget.cs - Awake）
- FindObjectsOfType<LiftUpTarget>() 找到所有展品
- 按名称自然排序（Mural 1 < Mural 2 < ... < Mural 12）
- 依次分配 exhibitIndex = 0, 1, 2, ..., 11
- Start() 中根据索引从数据库取内容
- Inspector 里手动填的内容优先于数据库

### 12. 场景切换（SceneController.cs）
- GameManager 物体挂在两个场景
- ChangeScene(1) → SceneManager.LoadScene(1)

---

## 项目文件结构

```
Assets/
├── Scenes/
│   ├── 01.unity            ← 主菜单
│   └── 02.unity            ← 3D 展馆
├── Scripts/
│   ├── Player.cs
│   ├── LiftUpTarget.cs
│   ├── DialogueUI.cs
│   ├── ExhibitDatabase.cs
│   └── SceneController.cs
├── Resources/
│   └── simhei.ttf           ← 中文字体
├── Display room/
│   ├── Prefabs/3D models/
│   ├── Prefabs/Lamp 10.prefab  ← 展柜预制体
│   ├── Materials/Architecture/ ← 建筑材质
│   ├── Textures/               ← 贴图
│   ├── Shaders/Glass ASE.shader ← 玻璃 Shader
│   └── Sky/Skyboxes/           ← 天空盒
├── FBX_STL_OBJ_C4D单体模型/   ← 12件瓷器 FBX
└── Sounds/
    └── On the way home.wav     ← 背景音乐
```

---

## 搭建流程回顾

1. 3ds Max / C4D 建好展馆和瓷器模型
2. 导出 FBX / OBJ 拖入 Unity
3. 给展馆贴材质（墙壁、地板、玻璃）
4. 拖 12 个 Lamp 10 展柜 Prefab 到场景，改名为 Mural 1~12
5. 每个展柜挂 LiftUpTarget 脚本
6. 放 Player 角色 + 碰撞墙
7. 加 Directional Light + 天空盒 + Reflection Probe
8. 挂背景音乐 AudioSource
9. 写 C# 脚本实现交互逻辑
10. 运行测试 → 导出

---

## 关键代码片段

### 悬停放大
```csharp
isHovered = false;
Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
RaycastHit hit;
if (Physics.Raycast(ray, out hit)
    && (hit.transform == transform || hit.transform.IsChildOf(transform)))
    isHovered = true;

hoverT = Mathf.Lerp(hoverT, isHovered ? 1f : 0f, hoverLerpSpeed * Time.deltaTime);
transform.localScale = Vector3.Lerp(originalScale, originalScale * hoverScale, hoverT);
```

### 玻璃滑动
```csharp
IEnumerator SlideGlass(bool open)
{
    Vector3 from = glassTransform.localPosition;
    Vector3 to = open
        ? glassOriginalLocalPos + new Vector3(0, glassSlideDistance, 0)
        : glassOriginalLocalPos;
    float t = 0f;
    while (t < glassSlideDuration)
    {
        t += Time.deltaTime;
        glassTransform.localPosition = Vector3.Lerp(from, to,
            Mathf.SmoothStep(0f, 1f, t / glassSlideDuration));
        yield return null;
    }
    glassTransform.localPosition = to;
}
```

### 交互序列编排
```csharp
IEnumerator InteractionSequence()
{
    isAnimating = true;
    yield return StartCoroutine(MoveToPosition(raisedPosition));  // 升起
    yield return StartCoroutine(SlideGlass(true));                 // 玻璃滑开
    DialogueUI.Instance.ShowDialogue(resolvedName, resolvedPages); // 弹对话
    while (DialogueUI.IsOpen) yield return null;                   // 等待关闭
    yield return StartCoroutine(MoveToPosition(originalPosition)); // 降回
    yield return StartCoroutine(SlideGlass(false));                // 玻璃滑回
    isAnimating = false;
}
```

---

> 备份日期：2026-06-14
> GitHub 仓库：litongnb/unity-porcelain-exhibition
