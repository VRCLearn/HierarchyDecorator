# 使用指南

[HierarchyDecorator](README.zh-CN.md)

<a id="installation" name="installation"></a>

## 安装

需要 **Unity 2022.3 或更高版本**。每个项目只安装一份，插件仅在编辑器中运行。

<a id="install-via-git" name="install-via-git"></a>

### 通过 Git 安装

在 Package Manager 中选择 **Add package from git URL**，输入下方地址。要固定版本，请在地址末尾加上 `#` 和[发行标签](https://github.com/VRCLearn/HierarchyDecorator/releases)。

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

如果已有本地源码，请选择 **Add package from disk**，然后选择 `Packages/com.vrclearn.hierarchydecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [添加 VPM 仓库](https://vrclearn.github.io/HierarchyDecorator/)，然后在项目中安装 **HierarchyDecorator**。VPM 会同时安装 EditorIcons 和 VRCIcons。

<details>
<summary><strong>手动添加 VPM 仓库</strong></summary>

将以下地址复制到包管理器中。

```text
https://vrclearn.github.io/HierarchyDecorator/index.json
```

</details>

<details>
<summary><strong>直接下载 UnityPackage</strong></summary>

从[最新发行版](https://github.com/VRCLearn/HierarchyDecorator/releases/latest)下载 `.unitypackage` 并导入 Unity。文件位于 `Assets/VRCLearn/HierarchyDecorator`。

</details>

通过 Git 或 UnityPackage 安装时，默认使用 Unity 原图标。需要额外图标时，再安装 [EditorIcons](https://github.com/VRCLearn/EditorIcons) 和 VRCIcons 等图标库。

<a id="usage" name="usage"></a>

## 使用指南

打开 **Tools → UnityDecorator → HierarchyDecorator → Settings**，或在 Preferences 中选择 **UnityDecorator → HierarchyDecorator**。

**个性化视图。** 行颜色和书签保存在个人设置中。修改 Unity 对象图标、启用状态、组件、标签或层会直接更改对象，可用 Unity 的撤销功能还原。

<details>
<summary><strong>导航 · 书签、搜索、折叠与场景切换</strong></summary>

- **把场景对象拖到顶栏**即可添加书签。可以一次拖入多个对象，也可以拖动书签排序。点击书签选中并高亮对象，右键菜单提供「移到最前」等操作，中键移除书签。添加、排序和移除都支持撤销与重做。移除书签不会删除对象。
- **窗口太窄？** 打开 **»** 筛选书签。已关闭场景中的对象仍在列表中，重新打开场景即可使用。未命名场景中的书签会保留位置，首次保存场景时才写入磁盘。直接关闭未保存的场景会丢弃临时书签。
- **点击放大镜**使用层级窗口原生搜索，按 Esc 返回工具栏。原生创建按钮仍在左侧。
- **点击折叠按钮**可保留选中对象、直接子对象及展开的上级路径，折叠同一场景的其他分支。预制体模式也支持此操作。**双击**只显示所有已加载场景的根对象。
- **点击场景名**可搜索项目中的场景，给常用场景加星即可置顶。选择已加载的场景会将其激活。选择新场景会替换原场景，若有未保存的修改会先提示。其他已打开的场景保持加载。

</details>

<details>
<summary><strong>整理 · 颜色、图标、标题与树形引导线</strong></summary>

**点击对象图标**或**按住 Alt 点击对象行**打开调色板。悬停预览，点击应用，选色时按住 Alt 可包含所有后代对象。嵌套区域各自保留缩进色带。

点击 **+** 添加颜色或选择项目纹理。在 **「外观 → 调色板」** 中导出或导入自定义色板。色板记录颜色值和纹理 GUID，目标项目需已有 GUID 相同的对应纹理。

#### 自动标题

给对象名称加上前缀和一个空格。规则只改变显示的文字，保留原始对象名。

| 示例 | 默认外观 |
| --- | --- |
| `= Environment` | 居中标题 |
| `- Lighting` | 左对齐副标题 |
| `+ Audio` | 居中强调标题 |

在 **「外观 → 标题样式」** 中拖动规则调整顺序，编辑或禁用规则，并设置是否在样式行显示标签、层和组件图标。按顺序应用首条匹配规则。可使用固定前缀并指定是否必须跟空格，也可使用从名称开头匹配的正则表达式。例如 `\[(.+?)\] (.+)` 会合并显示两个捕获组。无效表达式会跳过。可设置字体、字号、对齐方式、大小写及明暗主题的前景色与背景色。分隔线规则保留原生标签。

**「外观」** 还可设置两种主题的交替行背景、场景高亮及其粗细，并开启仅在悬停或选中时显示详情的精简模式。在 **「常规 → 层级」** 中可统一线条颜色并选择是否显示水平连接线。默认仅上层引导线为虚线，关闭「上层引导线使用虚线」即可全部改为实线。

</details>

<details>
<summary><strong>就地编辑 · 组件、标签、层与快捷键</strong></summary>

- **启用状态**　点击左侧复选框或圆点。开启「常规 → 启用状态 → 仅悬停时显示」后，指针移到对象行或左侧边距时才显示控件。按住 Shift 点击已选对象可将新状态应用到全部选中对象，包括屏幕外的对象。按住 Shift 点击选区外的对象只修改该对象。默认拖动只修改与起始行状态相同的行，多选时仅在选区内生效。「常规」提供四种深度模式，两项限制可分别开关。预制体模式下隐藏激活控件。
- **标签和层**　在「常规」中可分别开启，设置水平或垂直排列顺序、隐藏 Untagged，并选择默认色、纯色或按名称配色。多选时点击标签会修改整个选区，否则只修改点击的对象。层默认同时应用到直接子对象，也可设为仅修改目标或包含全部后代。
- **组件操作**　点击图标切换带启用复选框的组件。按住 Alt 点击可在浮动检查器中编辑，保持当前选择。若图标已合并，从菜单选择具体组件。点击图钉或拖动标题栏可固定窗口。默认每个组件最多可从层级窗口打开三个检查器。在「组件图标」中关闭「启用图标补充包」，即可在层级窗口、组件筛选器和浮动窗口中恢复 Unity 原生图标。图标补充包默认开启，与 InspectorDecorator 独立。可调整「每个组件的窗口上限」，或关闭「允许同一组件打开多个窗口」以复用同一窗口。右键点击单个组件打开 Unity 上下文菜单，按住 Shift 点击右键可隐藏该类型。
- **显示**　「组件」默认开启「隐藏 Transform」，关闭后会显示 Transform 和 RectTransform 图标。其他组件默认逐个显示。开启「合并相同组件」可合并同一 GameObject 上的同类型组件。不同类型即使图标相同也会分开显示。合并图标以第一个可切换组件为准，一次切换所有可操作成员。图标数量上限在合并后计算，0 表示不限。悬停在 **+N** 上查看名称，点击查看详情。脚本缺失会单独提示。
- **组件筛选**　在「组件」左侧分别设置 Unity 组件和脚本的默认规则。选择分类，或新建分组并从项目窗口拖入脚本。搜索只筛选当前列表。「全部重置」「全部显示」「全部排除」仅影响匹配的类型。
- **按类型设置**　勾选类型可显示，取消勾选可排除，即使分类默认值改变也保留该规则。右键点击类型并选择「默认」可恢复跟随分类。「已排除」列出所有明确排除的类型。
- **悬停快捷键**默认关闭。在「常规」中开启后，将焦点切到层级窗口，再把鼠标指向对象。

| 按键 | 操作 |
| --- | --- |
| A | 切换启用状态 |
| F | 在场景视图中聚焦对象 |
| D / Shift+D | 设置或清除默认父对象 |
| E / Shift+E | 展开或折叠分支，或只保留当前分支展开 |
| Ctrl/Cmd+Shift+E | 折叠全部分支 |
| X | 删除前要求确认，需单独开启 |

</details>

<details>
<summary><strong>可选组件图标包 · 安装与提供程序 API</strong></summary>

HierarchyDecorator 默认使用 Unity 组件图标。安装适用的图标包后，层级窗口和组件浏览器都会使用其中的图标。Unity 加载编辑器程序集时会自动发现图标包。

制作图标包时，在编辑器代码中加入以下程序集特性，并将 `Example.Icons` 替换为同一程序集内提供程序类的完整名称。

```csharp
[assembly: System.Reflection.AssemblyMetadata("VRCLearn.EditorIconRules", "Example.Icons")]
```

在注册的类中实现 `public static void RegisterComponentRules(System.Action<System.Type, string, long, System.Func<UnityEngine.Texture2D>> add)`。依次传入组件类型、原图标的 GUID 和本地文件 ID、生成图标的委托。未指定图标用 `null, 0`。规则自动适用于派生类，优先匹配最具体的类型，再按程序集全名的序数顺序和注册顺序选择。没有匹配时保留原图标。

</details>

<details>
<summary><strong>偏好设置与数据 · 语言、重置、共享调色板和存储</strong></summary>

显示选项和组件筛选规则保存在 `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset`。文件不存在时使用默认值。可在 Preferences 中调整这些设置。

可自动检测语言，或选择英语、日语、韩语、繁体中文、简体中文。点击 GitHub 旁的还原按钮并确认后，会重置显示、输入、样式和筛选规则，保留个人行颜色、书签和调色板条目。

HierarchyDecorator、ProjectDecorator 和 AnimationDecorator 通过 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 共享自定义色块和上次选择的颜色。HierarchyDecorator 与 ProjectDecorator 还共享自定义纹理的 GUID。各插件均可独立使用。右键点击自定义色块或图标可将其从调色板移除，已应用的颜色和图标保持不变。调色板修改和上次选择的颜色立即保存，不计入 Unity 撤销历史。撤销与重做作用于对象上设置的颜色或图标。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 会把整个调色板记入撤销历史。撤销旧版本的操作可能连同新版工具后来添加的色块或图标一起移除。建议先更新所有共享调色板的工具，再编辑调色板。

行颜色、对象书签和场景书签保存在 `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset`。还原偏好设置不会修改此文件。场景书签依赖场景 GUID，迁移项目时请保留 UnityDecorator 文件夹及场景元数据。**更改 Unity 对象图标、启用状态、组件、标签或层会修改对象本身。** 可使用 Unity 撤销操作。插件不添加运行时程序集。

编辑器扩展可通过实现 `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage` 添加偏好设置选项卡。实现类必须是带公共无参构造函数的具体类，并提供标题、排序值和 IMGUI 绘制方法。扩展页排在三个内置选项卡之后。

</details>
