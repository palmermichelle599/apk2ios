# APK统计器转iOS统计器移植工程

> 源包：`安卓统计器_1.1.81.apk.1`（com.x8178888.tiayht / 1.1.81）

## 一、先说结论

**APK 不能"一键转"成 IPA**，没有任何工具能把 Android 二进制直接变成 iOS 可执行文件。但你这个包有一个非常关键的好消息：

```
包名      com.x8178888.tiayht
版本      1.1.81 (versionCode 1)
目标框架  .NET 10  (net10.0-android)
UI 框架   .NET MAUI 10  (Microsoft.Maui.Controls)
运行时    Mono + 全 AOT（libaot-*.dll.so / libassemblies.arm64-v8a.blob.so）
依赖      TouchSocket, SQLite-net, Syncfusion.Maui.Toolkit, FFImageLoading,
          CommunityToolkit.Maui/Mvvm, MauiIcons, SkiaSharp
```

也就是说：**这不是 Java/Kotlin 原生应用，而是一份 C# 写的跨平台 MAUI 应用**。同一份 C# 编译到 `net10.0-ios` 就是 iOS App。所以真正可行的路线是「还原托管程序集 → 重建 MAUI 工程 → 编译 iOS」，本工程就是这条路线做出来的结果。

## 二、本工程做了什么

| 步骤 | 做法 | 结果 |
|---|---|---|
| 1. 解包 | `tar -xf` APK | 拿到 `AndroidManifest.xml`、`lib/**`、`res/**`、`assets/**` |
| 2. 取托管程序集 | 解析 `libassemblies.arm64-v8a.blob.so` 的 XABA 装配库（188 条记录，每条 `XALZ` 头 + LZ4 块），自写 LZ4 块解码还原出 **188 个 DLL**（23.6 MB） | `asm_raw/*.dll` |
| 3. 定位主程序 | `maui_public_lib.dll`（框架层，1.9 MB）+ `HeCai.dll`（应用层，495 KB） | — |
| 4. 反编译 | `ilspycmd 11.2.0.10050 -p` 生成可编译工程 | `HeCai/`、`maui_public_lib/` 共 **170 个 .cs 文件** |
| 5. 平台替换 | 去掉 4 处 Android 专有 API（`Android.App/Content/Views/AndroidX/Java.IO`），改为 MAUI 跨平台实现 | 见第五节 |
| 6. 反编译产物修复 | 批量修正 ILSpy 产物的非法 C#：`((X)this).` 基类调用、`op_Implicit` 显式调用、`base._002Ector()`、`[RelayCommand]` 重复生成、`BindableProperty.Create` 的 5 个委托参数、`Layout.PaddingProperty` 名字冲突、生成类私有嵌套类可见性等 | 共 7 类机械修正 |
| 7. 校验 | `dotnet build -p:LocalCheck=true`（net10.0） | **lib 0 error，app 0 error** |

## 三、目录结构

```
port/
├─ HeCai/                       应用工程（Exe，net10.0-ios）
│  ├─ HeCai.csproj
│  ├─ HeCai/
│  │  ├─ App.cs                 全局资源：Colors/Styles 合并、转换器、样式（原 App.xaml 编译产物）
│  │  ├─ AppShell.cs            Shell 路由表（WebViewPage/MoreMenu/SettingPage/NotePage/Lottery*…）
│  │  ├─ AppWindow.cs           主窗口（标题栏、日期选择器）
│  │  └─ MauiProgram.cs         ★重写为 iOS 宿主（原版用 AndroidLifecycle 注册 OnStop）
│  ├─ HeCai.mvcs.view.pages/    MainPage / MemoTiaomaPage / MoreMenu / SettingPage / SplashPage / VersionInfoPage
│  ├─ __XamlGeneratedCode__/    XAML 源生成器产物（Colors.xaml、Styles.xaml 的 C# 形态）
│  ├─ Platforms/iOS/            AppDelegate / Program / Info.plist / Entitlements.plist
│  └─ Resources/                AppIcon(1024²，带「APK统计器」文案；appicon-original.png 为原图)、Splash、Fonts(OpenSans ×2 + MauiMaterialAssets)
├─ maui_public_lib/             框架层工程（Library，net10.0-ios，158 个 .cs）
│  └─ 页面/组件/服务/模型：Tool_TongJi、Tool_TiaoMa、Tool_SaiXuan、LotteryTypeListPage、
│     LotterSingleListPage、StatusBarView、NavigationBarView、Ball_*、Zodiac*、
│     UpgradeServiceBase、AppInfoRegRecordService、LiveHttpClient、LivePlayerPrefs…
├─ asm_raw/                     还原出的 188 个托管 DLL（原始二进制，排错用）
├─ tools/                       APK 解包/装配库提取/manifest 解析脚本（可复现）
├─ .github/workflows/ios.yml    GitHub Actions：自动出未签名 IPA
├─ build-ios.sh                 macOS 本地一键出 IPA
└─ README.md
```

## 四、怎么构建出 IPA（两条路）

### 路线 A：没有 Mac —— 用 GitHub Actions

1. 把 `port/` 整个目录推到你的 GitHub 仓库（公开/私有都行）。
2. 仓库 → Actions → `build-ios-ipa` → Run workflow。
3. 约 20~40 分钟后下载 artifact `HeCai-unsigned-ipa`，里面是 `HeCai-unsigned.ipa`。

> macOS runner 免费额度：公开仓库无限，私有仓库每月 2000 分钟（macOS 按 10 倍折算，即约 200 分钟），够跑 5 次左右。

### 路线 B：有 Mac

```bash
# 需要：macOS 14+、Xcode 16+、.NET 10 SDK
cd port
chmod +x build-ios.sh
./build-ios.sh          # 产出 HeCai-unsigned.ipa
```

### 装上 iPhone（未签名 → 自签）

未签名 IPA 不能直接装，用下面任一方式用**你自己的 Apple ID** 签：

| 工具 | 平台 | 说明 |
|---|---|---|
| **Sideloadly** | Win/Mac | 插线，拖入 ipa，填 Apple ID，7 天有效，可自动续签 |
| **AltStore / SideStore** | Win+iPhone | 装到手机上，Wi-Fi 自动 7 天刷新 |
| **Xcode 直装** | Mac | `open HeCai.xcworkspace` → 选真机 → 改 Bundle ID → Run（免费账号 7 天） |

免费 Apple ID 限制：**7 天有效、最多 3 个 App、同时 1 台设备**；付费开发者账号（$99/年）为 1 年并可 TestFlight/上架。

> Bundle ID 若被占用（`com.x8178888.tiayht` 已在别人账号下注册），自签时改成 `com.你的名字.tiayht`，同时同步改 `Info.plist` 里的 `CFBundleIdentifier` 与 `Entitlements.plist` 的 keychain group。

## 五、和 Android 版的差异（重要，逐条看）

1. **机器码 / 设备注册**
   - 原版：读 `Settings.Secure.ANDROID_ID` / `Build.GetSerial()`。
   - iOS 版：`maui_public_lib.utils.MachineCodeTool` 改为「机型 + 首次启动生成的 GUID，持久化在 Preferences」。
   - 影响：**服务端如果按机器码绑定账号，iOS 上会是一台"新设备"**，需要在后台重新登记/授权。这是唯一无法在客户端绕过的差异。

2. **状态栏 / 导航栏高度**
   - 原版：`StatusBarView`/`NavigationBarView` 用 Android `Resources.GetIdentifier("status_bar_height")` 取像素。
   - iOS 版：改为安全区（刘海/灵动岛）估算，导航栏高度置 0（iOS 无虚拟导航栏）。

3. **应用内升级**
   - 原版：下载 APK → `FileProvider` → `Intent.ACTION_VIEW` 安装。
   - iOS 版：沙盒禁止自装 ipa，改为提示并跳 App Store。上架前建议直接隐藏"检查更新"入口。

4. **明文 HTTP**
   - 原版 `usesCleartextTraffic=true`。iOS 版在 `Info.plist` 开了 `NSAllowsArbitraryLoads`，否则连不上 http 服务器。上架审核会被问，建议服务器上 TLS。

5. **权限**
   - 原版要 `READ_MEDIA_IMAGES`、`WRITE_EXTERNAL_STORAGE`、`REQUEST_INSTALL_PACKAGES`；iOS 对应只保留相册/相机用途说明（已在 Info.plist 写好中文文案）。

6. **图标**
   - APK 内最高只有 192×192 的 `appicon.png`，已放大到 1024×1024 供 iOS 用；**建议拿原始设计稿重出**，否则会有轻微糊。

7. **数据库/偏好**
   - SQLite 表结构、`LivePlayerPrefs` 键名均未改，但 Android 的旧数据不会自动过来（沙盒不同），iOS 上是全新库。

## 六、本地校验命令（Windows 也能跑）

```powershell
# 语法/语义编译校验（不需要 Mac、不需要 MAUI workload）
dotnet build port/HeCai/HeCai.csproj -p:LocalCheck=true
# => maui_public_lib: 0 error ; HeCai: 0 error
```

`LocalCheck=true` 会把目标框架切到 `net10.0` 并关掉 `UseMaui`，用 NuGet 上的 `Microsoft.Maui.Controls 10.0.130` 做纯编译校验；正式构建时才走 `net10.0-ios` + `UseMaui`。

## 七、还要在 Mac 上过的几关（预判）

- **AOT/裁剪**：iOS 只能 AOT，`MtouchLink=SdkOnly` 已设置。若链接器报缺类型，把对应 `[Preserve]` 或 `TrimmerRootAssembly` 加上（`Syncfusion`、`FFImageLoading`、`TouchSocket` 反射较多，最可能需要）。
- **XAML 源生成器产物**：`__XamlGeneratedCode__` 里的类已能编译，但 iOS 上若某控件类型不存在（如 Windows 专属 `TitleBar`），会退化为空实现——目前仅 `AppWindow.cs` 用到，iOS 上窗口标题栏不显示属正常。
- **字体**：已在 `Info.plist` 的 `UIAppFonts` + `ConfigureFonts` 双注册；`OpenSans-Regular.ttf` 是从 Google Fonts 补的（APK 里只带了 Semibold）。
- **TouchSocket**：iOS 上需要 `NSLocalNetworkUsageDescription`（已加）；如服务器是内网 IP，首次连接会弹本地网络授权。

## 八、复现工具链

```bash
# 反编译
dotnet tool install ilspycmd --tool-path ./ilspy      # 11.2.0.10050
./ilspy/ilspycmd -p -o src_HeCai asm_raw/187_113.dll
# 装配库提取 / manifest 解析脚本在 tools/ 下（纯 Python，无第三方依赖）
```

## 九、命名与显示名（v2 变更）

| 位置 | 值 |
|---|---|
| 交付包名 | `APK统计器转iOS统计器移植工程.zip` |
| MAUI `ApplicationTitle` | `APK统计器` |
| `CFBundleDisplayName` / `CFBundleName` | `APK统计器`（主屏图标名字；iOS 只显示约 12 个字符，故用短名） |
| `CFBundleIdentifier` | `com.x8178888.tiayht`（未改；自签被占用时改这里 + Entitlements 的 keychain group） |
| 图标 | `Resources/AppIcon/appicon.png`：原图 + 品牌绿底 + 「APK统计器」文案；原版留档 `appicon-original.png` |

> 想换回纯原图：把 `HeCai.csproj` 里 `<MauiIcon Include="Resources\AppIcon\appicon.png" .../>` 改指向 `appicon-original.png`，或直接覆盖同名文件。

## 十、合规提醒

本工程是从**你自己提供的 APK** 还原出的源码级移植，仅用于在 iOS 设备上运行同一款工具。上架 App Store 前请确认：应用名/图标/内容不侵犯他人商标与著作权，服务器接口与账号体系由你方合法运营。
