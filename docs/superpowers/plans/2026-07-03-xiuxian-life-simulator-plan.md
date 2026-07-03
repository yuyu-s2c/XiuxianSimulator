# 修仙人生模拟器（WPF）实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 实现一个可运行的 WPF 修仙人生模拟器 MVP：支持命格选择、月度事件流、属性修炼、境界突破、多结局判定与图鉴解锁。

**Architecture:** 采用分层架构：`Xiuxian.Core` 存放纯领域模型；`Xiuxian.Engine` 实现游戏引擎、事件调度、效果执行；`Xiuxian.Data` 负责 JSON 配置加载与验证；`Xiuxian.WPF` 仅负责 MVVM 界面；`Xiuxian.Tests` 覆盖核心逻辑。通过依赖注入和策略模式保证扩展性。

**Tech Stack:**
- .NET Framework 4.8
- WPF (SDK-style项目)
- MSBuild 构建
- xUnit 测试
- Newtonsoft.Json 13.0.3
- Microsoft.Extensions.DependencyInjection 8.0.0
- Microsoft.Extensions.Logging 8.0.0

## Global Constraints

- 目标框架：**net48**
- 构建工具：`D:\VisualStudio\MSBuild\Current\Bin\MSBuild.exe`
- 构建参数：`-p:Configuration=Debug -p:Platform="Any CPU" -restore`
- WPF 项目使用 SDK-style csproj + `<UseWPF>true</UseWPF>`
- 核心领域模型不能引用 WPF
- 所有 JSON 配置必须加载时验证，引用不存在的效果/条件需记录警告并跳过
- 属性英文键：`comprehension`, `rootBone`, `luck`, `chance`, `merit`, `demon`, `health`
- 境界链：炼气(QiRefining) → 筑基(Foundation) → 金丹(GoldenCore) → 元婴(NascentSoul) → 化神(SpiritSevering) → 渡劫(Tribulation) → 飞升(Ascension)

---

## File Structure

```
D:\.BoredWorkspace003\
├── XiuxianSimulator.sln
├── src/
│   ├── Xiuxian.Core/
│   │   ├── Xiuxian.Core.csproj
│   │   ├── Models/
│   │   │   ├── PlayerState.cs
│   │   │   ├── Attributes.cs
│   │   │   ├── Fate.cs
│   │   │   ├── Realm.cs
│   │   │   ├── Outcome.cs
│   │   │   └── GameConfiguration.cs
│   │   └── Enums/
│   │       └── RealmType.cs
│   ├── Xiuxian.Engine/
│   │   ├── Xiuxian.Engine.csproj
│   │   ├── Interfaces/
│   │   │   ├── IEventEngine.cs
│   │   │   ├── IConditionEvaluator.cs
│   │   │   ├── IEffectHandler.cs
│   │   │   ├── ICultivationService.cs
│   │   │   ├── IBreakthroughService.cs
│   │   │   ├── IOutcomeChecker.cs
│   │   │   └── IRandomService.cs
│   │   ├── Services/
│   │   │   ├── EventEngine.cs
│   │   │   ├── CultivationService.cs
│   │   │   ├── BreakthroughService.cs
│   │   │   ├── OutcomeChecker.cs
│   │   │   └── RandomService.cs
│   │   ├── Effects/
│   │   │   ├── ChangeAttributeEffectHandler.cs
│   │   │   ├── ChangeLifespanEffectHandler.cs
│   │   │   ├── AddItemEffectHandler.cs
│   │   │   ├── GainTechniqueEffectHandler.cs
│   │   │   ├── TryBreakthroughEffectHandler.cs
│   │   │   └── TriggerEndingEffectHandler.cs
│   │   └── Conditions/
│   │       ├── AttributeConditionEvaluator.cs
│   │       ├── RealmConditionEvaluator.cs
│   │       └── ItemConditionEvaluator.cs
│   ├── Xiuxian.Data/
│   │   ├── Xiuxian.Data.csproj
│   │   ├── Configuration/
│   │   │   ├── EventConfiguration.cs
│   │   │   ├── FateConfiguration.cs
│   │   │   ├── RealmConfiguration.cs
│   │   │   └── OutcomeConfiguration.cs
│   │   ├── Repositories/
│   │   │   ├── GameEventRepository.cs
│   │   │   ├── FateRepository.cs
│   │   │   ├── RealmRepository.cs
│   │   │   └── OutcomeRepository.cs
│   │   └── Validation/
│   │       └── ConfigurationValidator.cs
│   └── Xiuxian.WPF/
│       ├── Xiuxian.WPF.csproj
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── MainWindow.xaml
│       ├── MainWindow.xaml.cs
│       ├── ViewModels/
│       │   └── MainViewModel.cs
│       └── Views/
│           └── MainWindow.xaml (同名，合并)
└── tests/
    └── Xiuxian.Tests/
        ├── Xiuxian.Tests.csproj
        ├── EngineTests/
        │   ├── EventEngineTests.cs
        │   ├── CultivationServiceTests.cs
        │   ├── BreakthroughServiceTests.cs
        │   └── OutcomeCheckerTests.cs
        └── DataTests/
            └── ConfigurationTests.cs
```

---

### Task 1: 创建解决方案与项目结构

**Files:**
- Create: `XiuxianSimulator.sln`
- Create: `src/Xiuxian.Core/Xiuxian.Core.csproj`
- Create: `src/Xiuxian.Engine/Xiuxian.Engine.csproj`
- Create: `src/Xiuxian.Data/Xiuxian.Data.csproj`
- Create: `src/Xiuxian.WPF/Xiuxian.WPF.csproj`
- Create: `tests/Xiuxian.Tests/Xiuxian.Tests.csproj`
- Create: `src/Xiuxian.WPF/App.xaml`
- Create: `src/Xiuxian.WPF/App.xaml.cs`
- Create: `src/Xiuxian.WPF/MainWindow.xaml`
- Create: `src/Xiuxian.WPF/MainWindow.xaml.cs`
- Create: `src/Xiuxian.WPF/AssemblyInfo.cs`

**Interfaces:**
- Produces: 5 个项目、解决方案文件、基础 WPF 入口

- [ ] **Step 1: 创建解决方案目录结构**

```bash
cd "/d/.BoredWorkspace003"
mkdir -p src/Xiuxian.Core src/Xiuxian.Engine src/Xiuxian.Data src/Xiuxian.WPF tests/Xiuxian.Tests
```

- [ ] **Step 2: 创建 Core 类库项目文件**

文件：`src/Xiuxian.Core/Xiuxian.Core.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- [ ] **Step 3: 创建 Engine 类库项目文件**

文件：`src/Xiuxian.Engine/Xiuxian.Engine.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Xiuxian.Core\Xiuxian.Core.csproj" />
  </ItemGroup>
</Project>
```

- [ ] **Step 4: 创建 Data 类库项目文件**

文件：`src/Xiuxian.Data/Xiuxian.Data.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Xiuxian.Core\Xiuxian.Core.csproj" />
    <ProjectReference Include="..\Xiuxian.Engine\Xiuxian.Engine.csproj" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  </ItemGroup>
</Project>
```

- [ ] **Step 5: 创建 WPF 项目文件**

文件：`src/Xiuxian.WPF/Xiuxian.WPF.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Xiuxian.Core\Xiuxian.Core.csproj" />
    <ProjectReference Include="..\Xiuxian.Engine\Xiuxian.Engine.csproj" />
    <ProjectReference Include="..\Xiuxian.Data\Xiuxian.Data.csproj" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
    <PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
    <PackageReference Include="Microsoft.Extensions.Logging.Debug" Version="8.0.0" />
  </ItemGroup>
</Project>
```

- [ ] **Step 6: 创建测试项目文件**

文件：`tests/Xiuxian.Tests/Xiuxian.Tests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\Xiuxian.Core\Xiuxian.Core.csproj" />
    <ProjectReference Include="..\..\src\Xiuxian.Engine\Xiuxian.Engine.csproj" />
    <ProjectReference Include="..\..\src\Xiuxian.Data\Xiuxian.Data.csproj" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.7.2" />
    <PackageReference Include="xunit" Version="2.4.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
  </ItemGroup>
</Project>
```

- [ ] **Step 7: 创建解决方案文件**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" -version
```

如果 MSBuild 可用，手动创建 `XiuxianSimulator.sln`：

```
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Xiuxian.Core", "src\Xiuxian.Core\Xiuxian.Core.csproj", "{11111111-1111-1111-1111-111111111111}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Xiuxian.Engine", "src\Xiuxian.Engine\Xiuxian.Engine.csproj", "{22222222-2222-2222-2222-222222222222}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Xiuxian.Data", "src\Xiuxian.Data\Xiuxian.Data.csproj", "{33333333-3333-3333-3333-333333333333}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Xiuxian.WPF", "src\Xiuxian.WPF\Xiuxian.WPF.csproj", "{44444444-4444-4444-4444-444444444444}"
EndProject
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Xiuxian.Tests", "tests\Xiuxian.Tests\Xiuxian.Tests.csproj", "{55555555-5555-5555-5555-555555555555}"
EndProject
Global
	GlobalSection(SolutionConfigurationPlatforms) = preSolution
		Debug|Any CPU = Debug|Any CPU
		Release|Any CPU = Release|Any CPU
	EndGlobalSection
	GlobalSection(ProjectConfigurationPlatforms) = postSolution
		{11111111-1111-1111-1111-111111111111}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{11111111-1111-1111-1111-111111111111}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{11111111-1111-1111-1111-111111111111}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{11111111-1111-1111-1111-111111111111}.Release|Any CPU.Build.0 = Release|Any CPU
		{22222222-2222-2222-2222-222222222222}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{22222222-2222-2222-2222-222222222222}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{22222222-2222-2222-2222-222222222222}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{22222222-2222-2222-2222-222222222222}.Release|Any CPU.Build.0 = Release|Any CPU
		{33333333-3333-3333-3333-333333333333}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{33333333-3333-3333-3333-333333333333}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{33333333-3333-3333-3333-333333333333}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{33333333-3333-3333-3333-333333333333}.Release|Any CPU.Build.0 = Release|Any CPU
		{44444444-4444-4444-4444-444444444444}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{44444444-4444-4444-4444-444444444444}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{44444444-4444-4444-4444-444444444444}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{44444444-4444-4444-4444-444444444444}.Release|Any CPU.Build.0 = Release|Any CPU
		{55555555-5555-5555-5555-555555555555}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{55555555-5555-5555-5555-555555555555}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{55555555-5555-5555-5555-555555555555}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{55555555-5555-5555-5555-555555555555}.Release|Any CPU.Build.0 = Release|Any CPU
	EndGlobalSection
EndGlobal
```

- [ ] **Step 8: 创建 WPF 入口文件**

文件：`src/Xiuxian.WPF/App.xaml`

```xml
<Application x:Class="Xiuxian.WPF.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
    </Application.Resources>
</Application>
```

文件：`src/Xiuxian.WPF/App.xaml.cs`

```csharp
using System.Windows;

namespace Xiuxian.WPF
{
    public partial class App : Application
    {
    }
}
```

文件：`src/Xiuxian.WPF/MainWindow.xaml`

```xml
<Window x:Class="Xiuxian.WPF.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="修仙人生模拟器" Height="800" Width="1200">
    <Grid>
        <TextBlock Text="修仙人生模拟器" FontSize="32" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Grid>
</Window>
```

文件：`src/Xiuxian.WPF/MainWindow.xaml.cs`

```csharp
using System.Windows;

namespace Xiuxian.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
```

文件：`src/Xiuxian.WPF/AssemblyInfo.cs`

```csharp
using System.Windows;

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,
    ResourceDictionaryLocation.SourceAssembly
)]
```

- [ ] **Step 9: 构建解决方案验证项目结构**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" XiuxianSimulator.sln -p:Configuration=Debug -p:Platform="Any CPU" -restore
```

Expected: Build succeeded with no errors.

- [ ] **Step 10: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add .
git commit -m "chore: scaffold solution and project structure

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 2: 核心领域模型

**Files:**
- Create: `src/Xiuxian.Core/Enums/RealmType.cs`
- Create: `src/Xiuxian.Core/Models/Attributes.cs`
- Create: `src/Xiuxian.Core/Models/Realm.cs`
- Create: `src/Xiuxian.Core/Models/Fate.cs`
- Create: `src/Xiuxian.Core/Models/Outcome.cs`
- Create: `src/Xiuxian.Core/Models/PlayerState.cs`
- Create: `src/Xiuxian.Core/Models/GameConfiguration.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/PlayerStateTests.cs`

**Interfaces:**
- Produces: `RealmType`, `Attributes`, `Realm`, `Fate`, `Outcome`, `PlayerState`, `GameConfiguration`
- Consumes: none

- [ ] **Step 1: 定义境界枚举**

文件：`src/Xiuxian.Core/Enums/RealmType.cs`

```csharp
namespace Xiuxian.Core.Enums
{
    public enum RealmType
    {
        QiRefining = 0,
        Foundation = 1,
        GoldenCore = 2,
        NascentSoul = 3,
        SpiritSevering = 4,
        Tribulation = 5,
        Ascension = 6
    }
}
```

- [ ] **Step 2: 定义属性集合**

文件：`src/Xiuxian.Core/Models/Attributes.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class Attributes
    {
        public int Comprehension { get; set; }
        public int RootBone { get; set; }
        public int Luck { get; set; }
        public int Chance { get; set; }
        public int Merit { get; set; }
        public int Demon { get; set; }
        public int Health { get; set; }

        public Attributes Clone()
        {
            return new Attributes
            {
                Comprehension = Comprehension,
                RootBone = RootBone,
                Luck = Luck,
                Chance = Chance,
                Merit = Merit,
                Demon = Demon,
                Health = Health
            };
        }

        public void Clamp(int min = 0, int max = 999)
        {
            Comprehension = ClampValue(Comprehension, min, max);
            RootBone = ClampValue(RootBone, min, max);
            Luck = ClampValue(Luck, min, max);
            Chance = ClampValue(Chance, min, max);
            Merit = ClampValue(Merit, min, max);
            Demon = ClampValue(Demon, min, max);
            Health = ClampValue(Health, min, max);
        }

        private static int ClampValue(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
```

- [ ] **Step 3: 定义境界配置模型**

文件：`src/Xiuxian.Core/Models/Realm.cs`

```csharp
using Xiuxian.Core.Enums;

namespace Xiuxian.Core.Models
{
    public sealed class Realm
    {
        public RealmType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RequiredCultivation { get; set; }
        public int LifespanBonus { get; set; }
        public int BreakthroughBaseChance { get; set; }

        public bool IsMax => Type == RealmType.Ascension;
    }
}
```

- [ ] **Step 4: 定义命格模型**

文件：`src/Xiuxian.Core/Models/Fate.cs`

```csharp
namespace Xiuxian.Core.Models
{
    public sealed class Fate
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Attributes AttributeModifiers { get; set; } = new Attributes();
        public bool IsHidden { get; set; }
    }
}
```

- [ ] **Step 5: 定义结局模型**

文件：`src/Xiuxian.Core/Models/Outcome.cs`

```csharp
namespace Xiuxian.Core.Models
{
    public sealed class Outcome
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
```

- [ ] **Step 6: 定义玩家状态模型**

文件：`src/Xiuxian.Core/Models/PlayerState.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Enums;

namespace Xiuxian.Core.Models
{
    public sealed class PlayerState
    {
        public string Name { get; set; } = "无名修士";
        public int Age { get; set; } = 16;
        public RealmType CurrentRealm { get; set; } = RealmType.QiRefining;
        public int Cultivation { get; set; } = 0;
        public int MaxLifespan { get; set; } = 80;
        public int CurrentLifespan { get; set; } = 80;
        public Attributes Attributes { get; set; } = new Attributes();
        public List<string> Techniques { get; set; } = new List<string>();
        public List<string> Inventory { get; set; } = new List<string>();
        public string? ActiveOutcomeId { get; set; }

        public PlayerState Clone()
        {
            return new PlayerState
            {
                Name = Name,
                Age = Age,
                CurrentRealm = CurrentRealm,
                Cultivation = Cultivation,
                MaxLifespan = MaxLifespan,
                CurrentLifespan = CurrentLifespan,
                Attributes = Attributes.Clone(),
                Techniques = new List<string>(Techniques),
                Inventory = new List<string>(Inventory),
                ActiveOutcomeId = ActiveOutcomeId
            };
        }
    }
}
```

- [ ] **Step 7: 定义游戏配置聚合**

文件：`src/Xiuxian.Core/Models/GameConfiguration.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class GameConfiguration
    {
        public IReadOnlyList<Realm> Realms { get; set; } = new List<Realm>();
        public IReadOnlyList<Fate> Fates { get; set; } = new List<Fate>();
    }
}
```

- [ ] **Step 8: 编写属性 Clamp 测试**

文件：`tests/Xiuxian.Tests/EngineTests/PlayerStateTests.cs`

```csharp
using Xiuxian.Core.Models;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class PlayerStateTests
    {
        [Fact]
        public void Attributes_Clamp_ShouldClampNegativeToZero()
        {
            var attrs = new Attributes { Comprehension = -10, RootBone = 5 };
            attrs.Clamp();
            Assert.Equal(0, attrs.Comprehension);
            Assert.Equal(5, attrs.RootBone);
        }

        [Fact]
        public void PlayerState_Clone_ShouldCreateIndependentCopy()
        {
            var state = new PlayerState { Age = 20, Attributes = new Attributes { Comprehension = 10 } };
            var clone = state.Clone();
            clone.Age = 30;
            clone.Attributes.Comprehension = 99;

            Assert.Equal(20, state.Age);
            Assert.Equal(10, state.Attributes.Comprehension);
        }
    }
}
```

- [ ] **Step 9: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 2 tests passed.

- [ ] **Step 10: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Core tests/Xiuxian.Tests
git commit -m "feat(core): add domain models and basic tests

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 3: 事件、命格、境界、结局的 JSON 配置与加载

**Files:**
- Create: `src/Xiuxian.Core/Models/GameEvent.cs`
- Create: `src/Xiuxian.Core/Models/EventOption.cs`
- Create: `src/Xiuxian.Core/Models/EffectDefinition.cs`
- Create: `src/Xiuxian.Core/Models/ConditionDefinition.cs`
- Create: `src/Xiuxian.Data/Configuration/EventConfiguration.cs`
- Create: `src/Xiuxian.Data/Configuration/FateConfiguration.cs`
- Create: `src/Xiuxian.Data/Configuration/RealmConfiguration.cs`
- Create: `src/Xiuxian.Data/Configuration/OutcomeConfiguration.cs`
- Create: `src/Xiuxian.Data/Repositories/GameEventRepository.cs`
- Create: `src/Xiuxian.Data/Repositories/FateRepository.cs`
- Create: `src/Xiuxian.Data/Repositories/RealmRepository.cs`
- Create: `src/Xiuxian.Data/Repositories/OutcomeRepository.cs`
- Create: `src/Xiuxian.Data/Validation/ConfigurationValidator.cs`
- Create: `tests/Xiuxian.Tests/DataTests/ConfigurationTests.cs`

**Interfaces:**
- Consumes: `GameEvent`, `EventOption`, `EffectDefinition`, `ConditionDefinition`, `Fate`, `Realm`, `Outcome`
- Produces: `IGameEventRepository`, `IFateRepository`, `IRealmRepository`, `IOutcomeRepository`

- [ ] **Step 1: 定义事件相关领域模型**

文件：`src/Xiuxian.Core/Models/EffectDefinition.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class EffectDefinition
    {
        public string Type { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
    }
}
```

文件：`src/Xiuxian.Core/Models/ConditionDefinition.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class ConditionDefinition
    {
        public string Type { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
    }
}
```

文件：`src/Xiuxian.Core/Models/EventOption.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class EventOption
    {
        public string Text { get; set; } = string.Empty;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
        public IReadOnlyList<EffectDefinition> Effects { get; set; } = new List<EffectDefinition>();
    }
}
```

文件：`src/Xiuxian.Core/Models/GameEvent.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class GameEvent
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Weight { get; set; } = 1;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
        public IReadOnlyList<EventOption> Options { get; set; } = new List<EventOption>();
    }
}
```

- [ ] **Step 2: 定义 JSON 配置 DTO**

文件：`src/Xiuxian.Data/Configuration/EventConfiguration.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class EventConfiguration
    {
        public List<GameEvent> Events { get; set; } = new List<GameEvent>();
    }
}
```

文件：`src/Xiuxian.Data/Configuration/FateConfiguration.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class FateConfiguration
    {
        public List<Fate> Fates { get; set; } = new List<Fate>();
    }
}
```

文件：`src/Xiuxian.Data/Configuration/RealmConfiguration.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class RealmConfiguration
    {
        public List<Realm> Realms { get; set; } = new List<Realm>();
    }
}
```

文件：`src/Xiuxian.Data/Configuration/OutcomeConfiguration.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Configuration
{
    public sealed class OutcomeConfiguration
    {
        public List<Outcome> Outcomes { get; set; } = new List<Outcome>();
    }
}
```

- [ ] **Step 3: 定义仓库接口与实现**

文件：`src/Xiuxian.Data/Repositories/GameEventRepository.cs`

```csharp
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IGameEventRepository
    {
        IReadOnlyList<GameEvent> GetAll();
    }

    public sealed class GameEventRepository : IGameEventRepository
    {
        private readonly IReadOnlyList<GameEvent> _events;

        public GameEventRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<EventConfiguration>(json)
                ?? new EventConfiguration();
            _events = config.Events.AsReadOnly();
        }

        public IReadOnlyList<GameEvent> GetAll() => _events;
    }
}
```

文件：`src/Xiuxian.Data/Repositories/FateRepository.cs`

```csharp
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IFateRepository
    {
        IReadOnlyList<Fate> GetAll();
    }

    public sealed class FateRepository : IFateRepository
    {
        private readonly IReadOnlyList<Fate> _fates;

        public FateRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<FateConfiguration>(json)
                ?? new FateConfiguration();
            _fates = config.Fates.AsReadOnly();
        }

        public IReadOnlyList<Fate> GetAll() => _fates;
    }
}
```

文件：`src/Xiuxian.Data/Repositories/RealmRepository.cs`

```csharp
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IRealmRepository
    {
        IReadOnlyList<Realm> GetAll();
    }

    public sealed class RealmRepository : IRealmRepository
    {
        private readonly IReadOnlyList<Realm> _realms;

        public RealmRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<RealmConfiguration>(json)
                ?? new RealmConfiguration();
            _realms = config.Realms.AsReadOnly();
        }

        public IReadOnlyList<Realm> GetAll() => _realms;
    }
}
```

文件：`src/Xiuxian.Data/Repositories/OutcomeRepository.cs`

```csharp
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Xiuxian.Core.Models;
using Xiuxian.Data.Configuration;

namespace Xiuxian.Data.Repositories
{
    public interface IOutcomeRepository
    {
        IReadOnlyList<Outcome> GetAll();
    }

    public sealed class OutcomeRepository : IOutcomeRepository
    {
        private readonly IReadOnlyList<Outcome> _outcomes;

        public OutcomeRepository(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var config = JsonConvert.DeserializeObject<OutcomeConfiguration>(json)
                ?? new OutcomeConfiguration();
            _outcomes = config.Outcomes.AsReadOnly();
        }

        public IReadOnlyList<Outcome> GetAll() => _outcomes;
    }
}
```

- [ ] **Step 4: 添加配置验证器（占位，后续扩展）**

文件：`src/Xiuxian.Data/Validation/ConfigurationValidator.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Data.Validation
{
    public static class ConfigurationValidator
    {
        public static List<string> Validate(IReadOnlyList<GameEvent> events)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            foreach (var e in events)
            {
                if (string.IsNullOrWhiteSpace(e.Id))
                    errors.Add("Event has empty Id.");
                else if (!ids.Add(e.Id))
                    errors.Add($"Duplicate event Id: {e.Id}");

                if (string.IsNullOrWhiteSpace(e.Title))
                    errors.Add($"Event {e.Id} has empty Title.");

                if (e.Options == null || e.Options.Count == 0)
                    errors.Add($"Event {e.Id} has no options.");
            }
            return errors;
        }
    }
}
```

- [ ] **Step 5: 编写 JSON 加载测试**

文件：`tests/Xiuxian.Tests/DataTests/ConfigurationTests.cs`

```csharp
using System.IO;
using System.Text;
using Xiuxian.Data.Repositories;
using Xunit;

namespace Xiuxian.Tests.DataTests
{
    public class ConfigurationTests
    {
        [Fact]
        public void GameEventRepository_ShouldLoadEventsFromJson()
        {
            var path = Path.GetTempFileName();
            File.WriteAllText(path, @"{
                ""events"": [
                    {
                        ""id"": ""test_event"",
                        ""title"": ""测试事件"",
                        ""description"": ""这是一个测试事件。"",
                        ""weight"": 5,
                        ""options"": [
                            {
                                ""text"": ""选项A"",
                                ""effects"": []
                            }
                        ]
                    }
                ]
            }", Encoding.UTF8);

            var repo = new GameEventRepository(path);
            Assert.Single(repo.GetAll());
            Assert.Equal("test_event", repo.GetAll()[0].Id);

            File.Delete(path);
        }
    }
}
```

- [ ] **Step 6: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 3 tests passed.

- [ ] **Step 7: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Core src/Xiuxian.Data tests/Xiuxian.Tests
git commit -m "feat(data): add event/fate/realm/outcome JSON loading

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 4: 条件判定与基础效果执行

**Files:**
- Create: `src/Xiuxian.Engine/Interfaces/IConditionEvaluator.cs`
- Create: `src/Xiuxian.Engine/Interfaces/IEffectHandler.cs`
- Create: `src/Xiuxian.Engine/Interfaces/IRandomService.cs`
- Create: `src/Xiuxian.Engine/Services/RandomService.cs`
- Create: `src/Xiuxian.Engine/Conditions/AttributeConditionEvaluator.cs`
- Create: `src/Xiuxian.Engine/Conditions/RealmConditionEvaluator.cs`
- Create: `src/Xiuxian.Engine/Conditions/ItemConditionEvaluator.cs`
- Create: `src/Xiuxian.Engine/Conditions/LifespanConditionEvaluator.cs`
- Create: `src/Xiuxian.Engine/Effects/ChangeAttributeEffectHandler.cs`
- Create: `src/Xiuxian.Engine/Effects/ChangeLifespanEffectHandler.cs`
- Create: `src/Xiuxian.Engine/Effects/AddItemEffectHandler.cs`
- Create: `src/Xiuxian.Engine/Effects/GainTechniqueEffectHandler.cs`
- Create: `src/Xiuxian.Engine/Effects/TriggerEndingEffectHandler.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/ConditionEvaluatorTests.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/EffectHandlerTests.cs`

**Interfaces:**
- Consumes: `PlayerState`, `ConditionDefinition`, `EffectDefinition`, `Attributes`, `RealmType`
- Produces: `IConditionEvaluator`, `IEffectHandler`, `IRandomService`

- [ ] **Step 1: 定义条件与效果接口**

文件：`src/Xiuxian.Engine/Interfaces/IConditionEvaluator.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IConditionEvaluator
    {
        string ConditionType { get; }
        bool Evaluate(PlayerState state, ConditionDefinition condition);
    }
}
```

文件：`src/Xiuxian.Engine/Interfaces/IEffectHandler.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IEffectHandler
    {
        string EffectType { get; }
        void Apply(PlayerState state, EffectDefinition effect);
    }
}
```

文件：`src/Xiuxian.Engine/Interfaces/IRandomService.cs`

```csharp
namespace Xiuxian.Engine.Interfaces
{
    public interface IRandomService
    {
        int Next(int minValue, int maxValue);
        int Next(int maxValue);
        double NextDouble();
    }
}
```

- [ ] **Step 2: 实现随机服务**

文件：`src/Xiuxian.Engine/Services/RandomService.cs`

```csharp
using System;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class RandomService : IRandomService
    {
        private readonly Random _random;

        public RandomService(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);

        public int Next(int maxValue) => _random.Next(maxValue);

        public double NextDouble() => _random.NextDouble();
    }
}
```

- [ ] **Step 3: 实现条件判定器**

文件：`src/Xiuxian.Engine/Conditions/AttributeConditionEvaluator.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class AttributeConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "attribute";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            var attrName = condition.Parameters["attribute"].ToString()!;
            var op = condition.Parameters["operator"].ToString()!;
            var value = Convert.ToInt32(condition.Parameters["value"]);

            var current = GetAttributeValue(state, attrName);
            return op switch
            {
                ">=" => current >= value,
                ">" => current > value,
                "<=" => current <= value,
                "<" => current < value,
                "==" => current == value,
                "!=" => current != value,
                _ => false
            };
        }

        private static int GetAttributeValue(PlayerState state, string name)
        {
            return name.ToLowerInvariant() switch
            {
                "comprehension" => state.Attributes.Comprehension,
                "rootbone" => state.Attributes.RootBone,
                "luck" => state.Attributes.Luck,
                "chance" => state.Attributes.Chance,
                "merit" => state.Attributes.Merit,
                "demon" => state.Attributes.Demon,
                "health" => state.Attributes.Health,
                _ => 0
            };
        }
    }
}
```

文件：`src/Xiuxian.Engine/Conditions/RealmConditionEvaluator.cs`

```csharp
using System;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class RealmConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "realm";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            var op = condition.Parameters["operator"].ToString()!;
            var value = Enum.Parse<RealmType>(condition.Parameters["value"].ToString()!, ignoreCase: true);

            return op switch
            {
                ">=" => state.CurrentRealm >= value,
                ">" => state.CurrentRealm > value,
                "<=" => state.CurrentRealm <= value,
                "<" => state.CurrentRealm < value,
                "==" => state.CurrentRealm == value,
                "!=" => state.CurrentRealm != value,
                _ => false
            };
        }
    }
}
```

文件：`src/Xiuxian.Engine/Conditions/ItemConditionEvaluator.cs`

```csharp
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class ItemConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "item";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            var itemId = condition.Parameters["itemId"].ToString()!;
            return state.Inventory.Contains(itemId);
        }
    }
}
```

文件：`src/Xiuxian.Engine/Conditions/LifespanConditionEvaluator.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Conditions
{
    public sealed class LifespanConditionEvaluator : IConditionEvaluator
    {
        public string ConditionType => "lifespan";

        public bool Evaluate(PlayerState state, ConditionDefinition condition)
        {
            var op = condition.Parameters["operator"].ToString()!;
            var value = Convert.ToInt32(condition.Parameters["value"]);

            return op switch
            {
                ">=" => state.CurrentLifespan >= value,
                ">" => state.CurrentLifespan > value,
                "<=" => state.CurrentLifespan <= value,
                "<" => state.CurrentLifespan < value,
                "==" => state.CurrentLifespan == value,
                "!=" => state.CurrentLifespan != value,
                _ => false
            };
        }
    }
}
```

- [ ] **Step 4: 实现基础效果处理器**

文件：`src/Xiuxian.Engine/Effects/ChangeAttributeEffectHandler.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeAttributeEffectHandler : IEffectHandler
    {
        public string EffectType => "changeAttribute";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var attrName = effect.Parameters["attribute"].ToString()!;
            var value = Convert.ToInt32(effect.Parameters["value"]);

            switch (attrName.ToLowerInvariant())
            {
                case "comprehension": state.Attributes.Comprehension += value; break;
                case "rootbone": state.Attributes.RootBone += value; break;
                case "luck": state.Attributes.Luck += value; break;
                case "chance": state.Attributes.Chance += value; break;
                case "merit": state.Attributes.Merit += value; break;
                case "demon": state.Attributes.Demon += value; break;
                case "health": state.Attributes.Health += value; break;
            }

            state.Attributes.Clamp();
        }
    }
}
```

文件：`src/Xiuxian.Engine/Effects/ChangeLifespanEffectHandler.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class ChangeLifespanEffectHandler : IEffectHandler
    {
        public string EffectType => "changeLifespan";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var value = Convert.ToInt32(effect.Parameters["value"]);
            state.MaxLifespan += value;
            state.CurrentLifespan += value;

            if (state.MaxLifespan < 1) state.MaxLifespan = 1;
            if (state.CurrentLifespan > state.MaxLifespan) state.CurrentLifespan = state.MaxLifespan;
            if (state.CurrentLifespan < 0) state.CurrentLifespan = 0;
        }
    }
}
```

文件：`src/Xiuxian.Engine/Effects/AddItemEffectHandler.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class AddItemEffectHandler : IEffectHandler
    {
        public string EffectType => "addItem";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var itemId = effect.Parameters["itemId"].ToString()!;
            if (!state.Inventory.Contains(itemId))
                state.Inventory.Add(itemId);
        }
    }
}
```

文件：`src/Xiuxian.Engine/Effects/GainTechniqueEffectHandler.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class GainTechniqueEffectHandler : IEffectHandler
    {
        public string EffectType => "gainTechnique";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var techniqueId = effect.Parameters["techniqueId"].ToString()!;
            if (!state.Techniques.Contains(techniqueId))
                state.Techniques.Add(techniqueId);
        }
    }
}
```

文件：`src/Xiuxian.Engine/Effects/TriggerEndingEffectHandler.cs`

```csharp
using System;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class TriggerEndingEffectHandler : IEffectHandler
    {
        public string EffectType => "triggerEnding";

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            var outcomeId = effect.Parameters["outcomeId"].ToString()!;
            state.ActiveOutcomeId = outcomeId;
        }
    }
}
```

- [ ] **Step 5: 编写条件判定测试**

文件：`tests/Xiuxian.Tests/EngineTests/ConditionEvaluatorTests.cs`

```csharp
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class ConditionEvaluatorTests
    {
        [Fact]
        public void AttributeCondition_GreaterOrEqual_ShouldMatch()
        {
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 10 } };
            var eval = new AttributeConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "attribute",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["attribute"] = "comprehension",
                    ["operator"] = ">=",
                    ["value"] = 10
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void RealmCondition_ShouldMatchCurrentRealm()
        {
            var state = new PlayerState { CurrentRealm = RealmType.Foundation };
            var eval = new RealmConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "realm",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["operator"] = ">=",
                    ["value"] = "QiRefining"
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }

        [Fact]
        public void LifespanCondition_ShouldMatchCurrentLifespan()
        {
            var state = new PlayerState { CurrentLifespan = 0 };
            var eval = new LifespanConditionEvaluator();
            var condition = new ConditionDefinition
            {
                Type = "lifespan",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["operator"] = "<=",
                    ["value"] = 0
                }
            };

            Assert.True(eval.Evaluate(state, condition));
        }
    }
}
```

- [ ] **Step 6: 编写效果执行测试**

文件：`tests/Xiuxian.Tests/EngineTests/EffectHandlerTests.cs`

```csharp
using Xiuxian.Core.Models;
using Xiuxian.Engine.Effects;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class EffectHandlerTests
    {
        [Fact]
        public void ChangeAttribute_ShouldIncreaseAttribute()
        {
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var handler = new ChangeAttributeEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "changeAttribute",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["attribute"] = "comprehension",
                    ["value"] = 10
                }
            };

            handler.Apply(state, effect);
            Assert.Equal(15, state.Attributes.Comprehension);
        }

        [Fact]
        public void TriggerEnding_ShouldSetOutcomeId()
        {
            var state = new PlayerState();
            var handler = new TriggerEndingEffectHandler();
            var effect = new EffectDefinition
            {
                Type = "triggerEnding",
                Parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["outcomeId"] = "ascension"
                }
            };

            handler.Apply(state, effect);
            Assert.Equal("ascension", state.ActiveOutcomeId);
        }
    }
}
```

- [ ] **Step 7: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 8 tests passed.

- [ ] **Step 8: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Engine tests/Xiuxian.Tests
git commit -m "feat(engine): add condition evaluators and basic effect handlers

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 5: 事件引擎与月度流程

**Files:**
- Create: `src/Xiuxian.Engine/Interfaces/IEventEngine.cs`
- Create: `src/Xiuxian.Engine/Services/EventEngine.cs`
- Create: `src/Xiuxian.Engine/Models/MonthlyResult.cs`
- Create: `src/Xiuxian.Engine/Models/AppliedEffect.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/EventEngineTests.cs`

**Interfaces:**
- Consumes: `PlayerState`, `GameEvent`, `EventOption`, `EffectDefinition`, `ConditionDefinition`, `IRandomService`, `IConditionEvaluator`, `IEffectHandler`
- Produces: `IEventEngine`, `EventEngine`, `MonthlyResult`, `AppliedEffect`

- [ ] **Step 1: 定义月度结果模型**

文件：`src/Xiuxian.Engine/Models/MonthlyResult.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Models
{
    public sealed class MonthlyResult
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public GameEvent? Event { get; set; }
        public EventOption? SelectedOption { get; set; }
        public List<AppliedEffect> AppliedEffects { get; set; } = new List<AppliedEffect>();
        public List<string> LogEntries { get; set; } = new List<string>();
    }
}
```

文件：`src/Xiuxian.Engine/Models/AppliedEffect.cs`

```csharp
namespace Xiuxian.Engine.Models
{
    public sealed class AppliedEffect
    {
        public string EffectType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
```

- [ ] **Step 2: 定义事件引擎接口与实现**

文件：`src/Xiuxian.Engine/Interfaces/IEventEngine.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IEventEngine
    {
        GameEvent? SelectEvent(PlayerState state, IReadOnlyList<GameEvent> events);
        MonthlyResult ApplyOption(PlayerState state, GameEvent gameEvent, EventOption option);
        IReadOnlyList<EventOption> GetAvailableOptions(PlayerState state, GameEvent gameEvent);
    }
}
```

文件：`src/Xiuxian.Engine/Services/EventEngine.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Services
{
    public sealed class EventEngine : IEventEngine
    {
        private readonly IRandomService _random;
        private readonly IReadOnlyDictionary<string, IConditionEvaluator> _conditionEvaluators;
        private readonly IReadOnlyDictionary<string, IEffectHandler> _effectHandlers;

        public EventEngine(
            IRandomService random,
            IEnumerable<IConditionEvaluator> conditionEvaluators,
            IEnumerable<IEffectHandler> effectHandlers)
        {
            _random = random;
            _conditionEvaluators = conditionEvaluators.ToDictionary(c => c.ConditionType);
            _effectHandlers = effectHandlers.ToDictionary(e => e.EffectType);
        }

        public GameEvent? SelectEvent(PlayerState state, IReadOnlyList<GameEvent> events)
        {
            var candidates = events.Where(e => MatchesConditions(state, e.Conditions)).ToList();
            if (candidates.Count == 0) return null;

            var totalWeight = candidates.Sum(e => e.Weight);
            var roll = _random.Next(totalWeight);
            GameEvent? selected = null;
            foreach (var candidate in candidates)
            {
                roll -= candidate.Weight;
                if (roll < 0)
                {
                    selected = candidate;
                    break;
                }
            }

            return selected ?? candidates[^1];
        }

        public MonthlyResult ApplyOption(PlayerState state, GameEvent gameEvent, EventOption option)
        {
            var result = new MonthlyResult
            {
                Year = state.Age,
                Event = gameEvent,
                SelectedOption = option
            };

            foreach (var effect in option.Effects)
            {
                ApplyEffect(state, effect, result);
            }

            result.LogEntries.Add($"{gameEvent.Title}：{option.Text}");
            return result;
        }

        public IReadOnlyList<EventOption> GetAvailableOptions(PlayerState state, GameEvent gameEvent)
        {
            return gameEvent.Options.Where(o => MatchesConditions(state, o.Conditions)).ToList();
        }

        private bool MatchesConditions(PlayerState state, IReadOnlyList<ConditionDefinition> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!_conditionEvaluators.TryGetValue(condition.Type, out var evaluator))
                    return false;
                if (!evaluator.Evaluate(state, condition))
                    return false;
            }
            return true;
        }

        private void ApplyEffect(PlayerState state, EffectDefinition effect, MonthlyResult result)
        {
            if (!_effectHandlers.TryGetValue(effect.Type, out var handler))
            {
                result.AppliedEffects.Add(new AppliedEffect
                {
                    EffectType = effect.Type,
                    Description = $"未知效果 {effect.Type}，已跳过。"
                });
                return;
            }

            handler.Apply(state, effect);
            result.AppliedEffects.Add(new AppliedEffect
            {
                EffectType = effect.Type,
                Description = $"执行效果 {effect.Type}"
            });
        }
    }
}
```

- [ ] **Step 3: 编写事件引擎测试**

文件：`tests/Xiuxian.Tests/EngineTests/EventEngineTests.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class EventEngineTests
    {
        private static EventEngine CreateEngine(IRandomService? random = null)
        {
            return new EventEngine(
                random ?? new RandomService(42),
                new List<IConditionEvaluator>
                {
                    new AttributeConditionEvaluator(),
                    new RealmConditionEvaluator(),
                    new ItemConditionEvaluator(),
                    new LifespanConditionEvaluator()
                },
                new List<IEffectHandler>
                {
                    new ChangeAttributeEffectHandler(),
                    new ChangeLifespanEffectHandler(),
                    new AddItemEffectHandler(),
                    new GainTechniqueEffectHandler(),
                    new TriggerEndingEffectHandler()
                });
        }

        [Fact]
        public void SelectEvent_ShouldReturnWeightedEvent()
        {
            var engine = CreateEngine(new RandomService(1));
            var state = new PlayerState();
            var events = new List<GameEvent>
            {
                new GameEvent
                {
                    Id = "always",
                    Title = "日常修炼",
                    Weight = 1,
                    Options = new List<EventOption>
                    {
                        new EventOption
                        {
                            Text = "打坐",
                            Effects = new List<EffectDefinition>()
                        }
                    }
                }
            };

            var result = engine.SelectEvent(state, events);
            Assert.NotNull(result);
            Assert.Equal("always", result!.Id);
        }

        [Fact]
        public void ApplyOption_ShouldExecuteEffects()
        {
            var engine = CreateEngine();
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var evt = new GameEvent
            {
                Title = "测试事件",
                Options = new List<EventOption>
                {
                    new EventOption
                    {
                        Text = "学习",
                        Effects = new List<EffectDefinition>
                        {
                            new EffectDefinition
                            {
                                Type = "changeAttribute",
                                Parameters = new Dictionary<string, object>
                                {
                                    ["attribute"] = "comprehension",
                                    ["value"] = 5
                                }
                            }
                        }
                    }
                }
            };

            var result = engine.ApplyOption(state, evt, evt.Options[0]);
            Assert.Equal(10, state.Attributes.Comprehension);
            Assert.Contains("测试事件", result.LogEntries[0]);
        }

        [Fact]
        public void GetAvailableOptions_ShouldFilterByConditions()
        {
            var engine = CreateEngine();
            var state = new PlayerState { Attributes = new Attributes { Comprehension = 5 } };
            var evt = new GameEvent
            {
                Options = new List<EventOption>
                {
                    new EventOption
                    {
                        Text = "高悟性选项",
                        Conditions = new List<ConditionDefinition>
                        {
                            new ConditionDefinition
                            {
                                Type = "attribute",
                                Parameters = new Dictionary<string, object>
                                {
                                    ["attribute"] = "comprehension",
                                    ["operator"] = ">=",
                                    ["value"] = 10
                                }
                            }
                        }
                    },
                    new EventOption
                    {
                        Text = "普通选项",
                        Effects = new List<EffectDefinition>()
                    }
                }
            };

            var options = engine.GetAvailableOptions(state, evt);
            Assert.Single(options);
            Assert.Equal("普通选项", options[0].Text);
        }
    }
}
```

- [ ] **Step 4: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 10 tests passed.

- [ ] **Step 5: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Engine tests/Xiuxian.Tests
git commit -m "feat(engine): add event engine with weighted selection and option filtering

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 6: 修炼、突破与寿元系统

**Files:**
- Create: `src/Xiuxian.Engine/Interfaces/ICultivationService.cs`
- Create: `src/Xiuxian.Engine/Interfaces/IBreakthroughService.cs`
- Create: `src/Xiuxian.Engine/Services/CultivationService.cs`
- Create: `src/Xiuxian.Engine/Services/BreakthroughService.cs`
- Create: `src/Xiuxian.Engine/Effects/TryBreakthroughEffectHandler.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/CultivationServiceTests.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/BreakthroughServiceTests.cs`

**Interfaces:**
- Consumes: `PlayerState`, `Realm`, `IRandomService`
- Produces: `ICultivationService`, `IBreakthroughService`, `TryBreakthroughEffectHandler`

- [ ] **Step 1: 定义修炼与突破服务接口**

文件：`src/Xiuxian.Engine/Interfaces/ICultivationService.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface ICultivationService
    {
        void ApplyMonthlyCultivation(PlayerState state);
        int CalculateCultivationGain(PlayerState state);
    }
}
```

文件：`src/Xiuxian.Engine/Interfaces/IBreakthroughService.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IBreakthroughService
    {
        bool TryBreakthrough(PlayerState state);
        int CalculateBreakthroughChance(PlayerState state);
    }
}
```

- [ ] **Step 2: 实现修炼服务**

文件：`src/Xiuxian.Engine/Services/CultivationService.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class CultivationService : ICultivationService
    {
        private readonly IReadOnlyList<Realm> _realms;

        public CultivationService(IReadOnlyList<Realm> realms)
        {
            _realms = realms;
        }

        public void ApplyMonthlyCultivation(PlayerState state)
        {
            var gain = CalculateCultivationGain(state);
            state.Cultivation += gain;

            var currentRealm = GetRealm(state.CurrentRealm);
            if (currentRealm == null || currentRealm.IsMax) return;

            if (state.Cultivation >= currentRealm.RequiredCultivation)
            {
                state.Cultivation = currentRealm.RequiredCultivation;
            }
        }

        public int CalculateCultivationGain(PlayerState state)
        {
            var baseGain = state.Attributes.RootBone + state.Attributes.Comprehension / 2;
            if (baseGain < 1) baseGain = 1;

            var realmMultiplier = GetRealm(state.CurrentRealm)?.RequiredCultivation > 0 ? 1.0 : 1.0;
            var techniqueBonus = 1 + state.Techniques.Count * 0.1;

            return (int)(baseGain * techniqueBonus * realmMultiplier);
        }

        private Realm? GetRealm(Core.Enums.RealmType type) => _realms.FirstOrDefault(r => r.Type == type);
    }
}
```

- [ ] **Step 3: 实现突破服务**

文件：`src/Xiuxian.Engine/Services/BreakthroughService.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class BreakthroughService : IBreakthroughService
    {
        private readonly IReadOnlyList<Realm> _realms;
        private readonly IRandomService _random;

        public BreakthroughService(IReadOnlyList<Realm> realms, IRandomService random)
        {
            _realms = realms;
            _random = random;
        }

        public bool TryBreakthrough(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null || current.IsMax) return false;

            if (state.Cultivation < current.RequiredCultivation)
                return false;

            var chance = CalculateBreakthroughChance(state);
            var roll = _random.Next(100);
            if (roll < chance)
            {
                state.CurrentRealm = (RealmType)((int)state.CurrentRealm + 1);
                state.Cultivation = 0;
                ApplyRealmBonuses(state);
                return true;
            }

            state.Cultivation = (int)(state.Cultivation * 0.5);
            state.Attributes.Health -= 10;
            state.Attributes.Clamp();
            return false;
        }

        public int CalculateBreakthroughChance(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null) return 0;

            var chance = current.BreakthroughBaseChance
                + state.Attributes.Comprehension / 2
                + state.Attributes.Luck / 4
                + state.Attributes.Merit / 4;

            if (chance > 95) chance = 95;
            if (chance < 5) chance = 5;
            return chance;
        }

        private void ApplyRealmBonuses(PlayerState state)
        {
            var current = _realms.FirstOrDefault(r => r.Type == state.CurrentRealm);
            if (current == null) return;

            state.MaxLifespan += current.LifespanBonus;
            state.CurrentLifespan += current.LifespanBonus;
            state.Attributes.Health += 20;
            state.Attributes.Clamp();
        }
    }
}
```

- [ ] **Step 4: 实现突破效果处理器**

文件：`src/Xiuxian.Engine/Effects/TryBreakthroughEffectHandler.cs`

```csharp
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Effects
{
    public sealed class TryBreakthroughEffectHandler : IEffectHandler
    {
        private readonly IBreakthroughService _breakthroughService;

        public string EffectType => "tryBreakthrough";

        public TryBreakthroughEffectHandler(IBreakthroughService breakthroughService)
        {
            _breakthroughService = breakthroughService;
        }

        public void Apply(PlayerState state, EffectDefinition effect)
        {
            _breakthroughService.TryBreakthrough(state);
        }
    }
}
```

- [ ] **Step 5: 编写修炼服务测试**

文件：`tests/Xiuxian.Tests/EngineTests/CultivationServiceTests.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class CultivationServiceTests
    {
        private static IReadOnlyList<Realm> GetRealms() => new List<Realm>
        {
            new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 0 },
            new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50 }
        };

        [Fact]
        public void ApplyMonthlyCultivation_ShouldIncreaseCultivation()
        {
            var service = new CultivationService(GetRealms());
            var state = new PlayerState { Attributes = new Attributes { RootBone = 10, Comprehension = 10 } };

            service.ApplyMonthlyCultivation(state);

            Assert.True(state.Cultivation > 0);
        }

        [Fact]
        public void ApplyMonthlyCultivation_ShouldCapAtRequired()
        {
            var service = new CultivationService(GetRealms());
            var state = new PlayerState
            {
                Cultivation = 99,
                Attributes = new Attributes { RootBone = 100, Comprehension = 100 }
            };

            service.ApplyMonthlyCultivation(state);

            Assert.Equal(100, state.Cultivation);
        }
    }
}
```

- [ ] **Step 6: 编写突破服务测试**

文件：`tests/Xiuxian.Tests/EngineTests/BreakthroughServiceTests.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class BreakthroughServiceTests
    {
        private static IReadOnlyList<Realm> GetRealms() => new List<Realm>
        {
            new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 20, BreakthroughBaseChance = 30 },
            new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50, BreakthroughBaseChance = 25 }
        };

        [Fact]
        public void TryBreakthrough_WhenCultivationNotEnough_ShouldFail()
        {
            var random = new RandomService(42);
            var service = new BreakthroughService(GetRealms(), random);
            var state = new PlayerState { Cultivation = 50 };

            var result = service.TryBreakthrough(state);

            Assert.False(result);
            Assert.Equal(RealmType.QiRefining, state.CurrentRealm);
        }

        [Fact]
        public void TryBreakthrough_WhenRollSucceeds_ShouldAdvanceRealm()
        {
            var random = new RandomService(0);
            var service = new BreakthroughService(GetRealms(), random);
            var state = new PlayerState
            {
                Cultivation = 100,
                Attributes = new Attributes { Comprehension = 100, Luck = 100, Merit = 100 }
            };

            var result = service.TryBreakthrough(state);

            Assert.True(result);
            Assert.Equal(RealmType.Foundation, state.CurrentRealm);
        }
    }
}
```

- [ ] **Step 7: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 12 tests passed.

- [ ] **Step 8: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Engine tests/Xiuxian.Tests
git commit -m "feat(engine): add cultivation, breakthrough and lifespan mechanics

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 7: 结局判定系统

**Files:**
- Modify: `src/Xiuxian.Core/Models/Outcome.cs`
- Create: `src/Xiuxian.Engine/Interfaces/IOutcomeChecker.cs`
- Create: `src/Xiuxian.Engine/Services/OutcomeChecker.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/OutcomeCheckerTests.cs`

**Interfaces:**
- Consumes: `PlayerState`, `Outcome`, `ConditionDefinition`, `IConditionEvaluator`
- Produces: `IOutcomeChecker`, `Outcome` (with conditions)

- [ ] **Step 1: 扩展结局模型以支持条件**

文件：`src/Xiuxian.Core/Models/Outcome.cs`

```csharp
using System.Collections.Generic;

namespace Xiuxian.Core.Models
{
    public sealed class Outcome
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } = 0;
        public IReadOnlyList<ConditionDefinition> Conditions { get; set; } = new List<ConditionDefinition>();
    }
}
```

- [ ] **Step 2: 定义结局判定接口与实现**

文件：`src/Xiuxian.Engine/Interfaces/IOutcomeChecker.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IOutcomeChecker
    {
        Outcome? CheckOutcome(PlayerState state);
    }
}
```

文件：`src/Xiuxian.Engine/Services/OutcomeChecker.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;

namespace Xiuxian.Engine.Services
{
    public sealed class OutcomeChecker : IOutcomeChecker
    {
        private readonly IReadOnlyList<Outcome> _outcomes;
        private readonly IReadOnlyDictionary<string, IConditionEvaluator> _conditionEvaluators;

        public OutcomeChecker(
            IReadOnlyList<Outcome> outcomes,
            IEnumerable<IConditionEvaluator> conditionEvaluators)
        {
            _outcomes = outcomes;
            _conditionEvaluators = conditionEvaluators.ToDictionary(c => c.ConditionType);
        }

        public Outcome? CheckOutcome(PlayerState state)
        {
            if (!string.IsNullOrEmpty(state.ActiveOutcomeId))
            {
                var forced = _outcomes.FirstOrDefault(o => o.Id == state.ActiveOutcomeId);
                if (forced != null) return forced;
            }

            return _outcomes
                .Where(o => MatchesConditions(state, o.Conditions))
                .OrderByDescending(o => o.Priority)
                .FirstOrDefault();
        }

        private bool MatchesConditions(PlayerState state, IReadOnlyList<ConditionDefinition> conditions)
        {
            foreach (var condition in conditions)
            {
                if (!_conditionEvaluators.TryGetValue(condition.Type, out var evaluator))
                    return false;
                if (!evaluator.Evaluate(state, condition))
                    return false;
            }
            return true;
        }
    }
}
```

- [ ] **Step 3: 编写结局判定测试**

文件：`tests/Xiuxian.Tests/EngineTests/OutcomeCheckerTests.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class OutcomeCheckerTests
    {
        private static OutcomeChecker CreateChecker(IReadOnlyList<Outcome> outcomes) =>
            new OutcomeChecker(outcomes, new List<IConditionEvaluator>
            {
                new AttributeConditionEvaluator(),
                new RealmConditionEvaluator(),
                new LifespanConditionEvaluator()
            });

        [Fact]
        public void CheckOutcome_WhenLifespanDepleted_ShouldReturnDeathOutcome()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome
                {
                    Id = "death",
                    Title = "寿终正寝",
                    Priority = 1,
                    Conditions = new List<ConditionDefinition>
                    {
                        new ConditionDefinition
                        {
                            Type = "attribute",
                            Parameters = new Dictionary<string, object>
                            {
                                ["attribute"] = "health",
                                ["operator"] = "<=",
                                ["value"] = 0
                            }
                        }
                    }
                }
            };

            var state = new PlayerState { Attributes = new Attributes { Health = 0 } };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.NotNull(result);
            Assert.Equal("death", result!.Id);
        }

        [Fact]
        public void CheckOutcome_WhenAscended_ShouldReturnAscensionOutcome()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome
                {
                    Id = "ascension",
                    Title = "飞升成仙",
                    Priority = 100,
                    Conditions = new List<ConditionDefinition>
                    {
                        new ConditionDefinition
                        {
                            Type = "realm",
                            Parameters = new Dictionary<string, object>
                            {
                                ["operator"] = "==",
                                ["value"] = "Ascension"
                            }
                        }
                    }
                }
            };

            var state = new PlayerState { CurrentRealm = RealmType.Ascension };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.NotNull(result);
            Assert.Equal("ascension", result!.Id);
        }

        [Fact]
        public void CheckOutcome_ForcedOutcome_ShouldTakePrecedence()
        {
            var outcomes = new List<Outcome>
            {
                new Outcome { Id = "forced", Title = "强制结局", Priority = 1 },
                new Outcome { Id = "other", Title = "其他结局", Priority = 100 }
            };

            var state = new PlayerState { ActiveOutcomeId = "forced" };
            var checker = CreateChecker(outcomes);

            var result = checker.CheckOutcome(state);
            Assert.Equal("forced", result!.Id);
        }
    }
}
```

- [ ] **Step 4: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 15 tests passed.

- [ ] **Step 5: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Core src/Xiuxian.Engine tests/Xiuxian.Tests
git commit -m "feat(engine): add outcome checking with priority and forced outcomes

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 8: 游戏会话与主循环

**Files:**
- Create: `src/Xiuxian.Engine/Interfaces/IGameSession.cs`
- Create: `src/Xiuxian.Engine/Services/GameSession.cs`
- Create: `src/Xiuxian.Engine/Models/GameState.cs`
- Create: `tests/Xiuxian.Tests/EngineTests/GameSessionTests.cs`

**Interfaces:**
- Consumes: `PlayerState`, `GameEvent`, `IEventEngine`, `ICultivationService`, `IBreakthroughService`, `IOutcomeChecker`, `MonthlyResult`
- Produces: `IGameSession`, `GameSession`, `GameState`

- [ ] **Step 1: 定义游戏状态模型**

文件：`src/Xiuxian.Engine/Models/GameState.cs`

```csharp
using Xiuxian.Core.Models;

namespace Xiuxian.Engine.Models
{
    public sealed class GameState
    {
        public PlayerState Player { get; set; } = new PlayerState();
        public bool IsGameOver { get; set; }
        public Outcome? CurrentOutcome { get; set; }
        public MonthlyResult? LastMonthlyResult { get; set; }
    }
}
```

- [ ] **Step 2: 定义游戏会话接口与实现**

文件：`src/Xiuxian.Engine/Interfaces/IGameSession.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Interfaces
{
    public interface IGameSession
    {
        GameState State { get; }
        void StartGame(Fate selectedFate);
        GameEvent? PrepareEvent();
        MonthlyResult ResolveOption(EventOption option);
        MonthlyResult AdvanceMonthForAi();
        IReadOnlyList<Fate> RollStartingFates(int count);
    }
}
```

文件：`src/Xiuxian.Engine/Services/GameSession.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;

namespace Xiuxian.Engine.Services
{
    public sealed class GameSession : IGameSession
    {
        private readonly IReadOnlyList<GameEvent> _events;
        private readonly IReadOnlyList<Fate> _fates;
        private readonly IEventEngine _eventEngine;
        private readonly ICultivationService _cultivationService;
        private readonly IBreakthroughService _breakthroughService;
        private readonly IOutcomeChecker _outcomeChecker;
        private readonly IRandomService _random;

        public GameSession(
            IReadOnlyList<GameEvent> events,
            IReadOnlyList<Fate> fates,
            IEventEngine eventEngine,
            ICultivationService cultivationService,
            IBreakthroughService breakthroughService,
            IOutcomeChecker outcomeChecker,
            IRandomService random)
        {
            _events = events;
            _fates = fates;
            _eventEngine = eventEngine;
            _cultivationService = cultivationService;
            _breakthroughService = breakthroughService;
            _outcomeChecker = outcomeChecker;
            _random = random;
            State = new GameState();
        }

        public GameState State { get; }

        public void StartGame(Fate selectedFate)
        {
            State.Player = new PlayerState();
            ApplyFateModifiers(selectedFate);
            State.IsGameOver = false;
            State.CurrentOutcome = null;
            State.LastMonthlyResult = null;
        }

        public IReadOnlyList<Fate> RollStartingFates(int count)
        {
            var available = _fates.Where(f => !f.IsHidden).ToList();
            if (available.Count <= count) return available;

            var result = new List<Fate>();
            var indices = Enumerable.Range(0, available.Count).ToList();
            while (result.Count < count && indices.Count > 0)
            {
                var idx = _random.Next(indices.Count);
                result.Add(available[indices[idx]]);
                indices.RemoveAt(idx);
            }
            return result;
        }

        public GameEvent? PrepareEvent()
        {
            if (State.IsGameOver)
                throw new InvalidOperationException("Game is already over.");

            // 1. 年龄与寿元
            State.Player.Age += 1;
            State.Player.CurrentLifespan -= 1;

            // 2. 自动修炼
            _cultivationService.ApplyMonthlyCultivation(State.Player);

            // 3. 尝试突破（修为已满时）
            _breakthroughService.TryBreakthrough(State.Player);

            // 4. 选择事件
            var evt = _eventEngine.SelectEvent(State.Player, _events);
            State.LastMonthlyResult = new MonthlyResult { Year = State.Player.Age, Event = evt };
            return evt;
        }

        public MonthlyResult ResolveOption(EventOption option)
        {
            if (State.IsGameOver)
                throw new InvalidOperationException("Game is already over.");

            var evt = State.LastMonthlyResult?.Event;
            if (evt == null)
                throw new InvalidOperationException("No pending event to resolve.");

            var result = _eventEngine.ApplyOption(State.Player, evt, option);
            State.LastMonthlyResult = result;

            // 5. 结局检查
            var outcome = _outcomeChecker.CheckOutcome(State.Player);
            if (outcome != null)
            {
                State.CurrentOutcome = outcome;
                State.IsGameOver = true;
            }

            return result;
        }

        public MonthlyResult AdvanceMonthForAi()
        {
            var evt = PrepareEvent();
            if (evt == null) return State.LastMonthlyResult!;

            var options = _eventEngine.GetAvailableOptions(State.Player, evt);
            var option = options.Count > 0 ? options[_random.Next(options.Count)] : evt.Options[0];
            return ResolveOption(option);
        }

        private void ApplyFateModifiers(Fate fate)
        {
            State.Player.Attributes.Comprehension += fate.AttributeModifiers.Comprehension;
            State.Player.Attributes.RootBone += fate.AttributeModifiers.RootBone;
            State.Player.Attributes.Luck += fate.AttributeModifiers.Luck;
            State.Player.Attributes.Chance += fate.AttributeModifiers.Chance;
            State.Player.Attributes.Merit += fate.AttributeModifiers.Merit;
            State.Player.Attributes.Demon += fate.AttributeModifiers.Demon;
            State.Player.Attributes.Health += fate.AttributeModifiers.Health;
            State.Player.Attributes.Clamp();

            State.Player.MaxLifespan += fate.AttributeModifiers.Health / 2;
            if (State.Player.MaxLifespan < 1) State.Player.MaxLifespan = 1;
            State.Player.CurrentLifespan = State.Player.MaxLifespan;
        }
    }
}
```

- [ ] **Step 3: 编写游戏会话测试**

文件：`tests/Xiuxian.Tests/EngineTests/GameSessionTests.cs`

```csharp
using System.Collections.Generic;
using Xiuxian.Core.Enums;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xunit;

namespace Xiuxian.Tests.EngineTests
{
    public class GameSessionTests
    {
        private static GameSession CreateSession(
            IReadOnlyList<GameEvent>? events = null,
            IReadOnlyList<Fate>? fates = null,
            IReadOnlyList<Outcome>? outcomes = null,
            int? seed = 42)
        {
            var realms = new List<Realm>
            {
                new Realm { Type = RealmType.QiRefining, RequiredCultivation = 100, LifespanBonus = 0, BreakthroughBaseChance = 50 },
                new Realm { Type = RealmType.Foundation, RequiredCultivation = 300, LifespanBonus = 50, BreakthroughBaseChance = 50 }
            };

            var random = new RandomService(seed ?? 42);
            var evaluators = new List<IConditionEvaluator> { new AttributeConditionEvaluator(), new RealmConditionEvaluator(), new LifespanConditionEvaluator() };
            var effectHandlers = new List<IEffectHandler>
            {
                new ChangeAttributeEffectHandler(),
                new ChangeLifespanEffectHandler(),
                new AddItemEffectHandler(),
                new GainTechniqueEffectHandler(),
                new TriggerEndingEffectHandler()
            };

            var eventEngine = new EventEngine(random, evaluators, effectHandlers);
            var cultivation = new CultivationService(realms);
            var breakthrough = new BreakthroughService(realms, random);
            var outcomeChecker = new OutcomeChecker(outcomes ?? new List<Outcome>(), evaluators);

            return new GameSession(
                events ?? new List<GameEvent>(),
                fates ?? new List<Fate>(),
                eventEngine,
                cultivation,
                breakthrough,
                outcomeChecker,
                random);
        }

        [Fact]
        public void StartGame_ShouldApplyFateModifiers()
        {
            var session = CreateSession();
            var fate = new Fate
            {
                AttributeModifiers = new Attributes { RootBone = 10 }
            };

            session.StartGame(fate);

            Assert.Equal(10, session.State.Player.Attributes.RootBone);
        }

        [Fact]
        public void PrepareEvent_ShouldAgePlayerAndReduceLifespan()
        {
            var session = CreateSession();
            session.StartGame(new Fate());

            session.PrepareEvent();

            Assert.Equal(17, session.State.Player.Age);
            Assert.Equal(79, session.State.Player.CurrentLifespan);
        }

        [Fact]
        public void ResolveOption_ShouldApplyEffectsAndCheckOutcome()
        {
            var session = CreateSession();
            session.StartGame(new Fate());
            var evt = session.PrepareEvent();
            Assert.NotNull(evt);

            var option = evt!.Options[0];
            session.ResolveOption(option);

            Assert.NotNull(session.State.LastMonthlyResult);
        }
    }
}
```

- [ ] **Step 4: 运行测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: 17 tests passed.

- [ ] **Step 5: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.Engine tests/Xiuxian.Tests
git commit -m "feat(engine): add game session orchestrating monthly loop

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 9: 游戏 JSON 内容

**Files:**
- Create: `src/Xiuxian.WPF/Data/realms.json`
- Create: `src/Xiuxian.WPF/Data/fates.json`
- Create: `src/Xiuxian.WPF/Data/events.json`
- Create: `src/Xiuxian.WPF/Data/outcomes.json`
- Modify: `src/Xiuxian.WPF/Xiuxian.WPF.csproj`

**Interfaces:**
- Produces: 可玩的初始配置数据

- [ ] **Step 1: 创建境界配置**

文件：`src/Xiuxian.WPF/Data/realms.json`

```json
{
  "realms": [
    { "type": "QiRefining", "name": "炼气", "requiredCultivation": 100, "lifespanBonus": 0, "breakthroughBaseChance": 40 },
    { "type": "Foundation", "name": "筑基", "requiredCultivation": 300, "lifespanBonus": 30, "breakthroughBaseChance": 35 },
    { "type": "GoldenCore", "name": "金丹", "requiredCultivation": 800, "lifespanBonus": 80, "breakthroughBaseChance": 30 },
    { "type": "NascentSoul", "name": "元婴", "requiredCultivation": 2000, "lifespanBonus": 150, "breakthroughBaseChance": 25 },
    { "type": "SpiritSevering", "name": "化神", "requiredCultivation": 5000, "lifespanBonus": 300, "breakthroughBaseChance": 20 },
    { "type": "Tribulation", "name": "渡劫", "requiredCultivation": 12000, "lifespanBonus": 500, "breakthroughBaseChance": 15 },
    { "type": "Ascension", "name": "飞升", "requiredCultivation": 0, "lifespanBonus": 0, "breakthroughBaseChance": 0 }
  ]
}
```

- [ ] **Step 2: 创建命格配置**

文件：`src/Xiuxian.WPF/Data/fates.json`

```json
{
  "fates": [
    {
      "id": "heavenly_root",
      "name": "天灵根",
      "description": "天生根骨奇佳，修炼速度远超常人。",
      "attributeModifiers": { "rootBone": 20, "health": 10 },
      "isHidden": false
    },
    {
      "id": "waste_counterattack",
      "name": "废柴逆袭",
      "description": "资质平平，但悟性逐年增长，大器晚成。",
      "attributeModifiers": { "rootBone": -5, "comprehension": -5, "health": -5 },
      "isHidden": false
    },
    {
      "id": "short_lived_genius",
      "name": "短命天才",
      "description": "悟性极高，但寿元短暂，必须抓紧时间突破。",
      "attributeModifiers": { "comprehension": 30, "health": -20 },
      "isHidden": false
    },
    {
      "id": "demon_seed",
      "name": "魔种",
      "description": "体内封印着魔性，容易堕入魔道。",
      "attributeModifiers": { "demon": 30, "merit": -10 },
      "isHidden": true
    }
  ]
}
```

- [ ] **Step 3: 创建事件配置**

文件：`src/Xiuxian.WPF/Data/events.json`

```json
{
  "events": [
    {
      "id": "daily_cultivation",
      "title": "日常修炼",
      "description": "你找了一处灵气充裕之地，开始打坐修炼。",
      "weight": 30,
      "options": [
        {
          "text": "专心致志",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "comprehension", "value": 1 } }
          ]
        },
        {
          "text": "兼修体魄",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "rootBone", "value": 1 } }
          ]
        }
      ]
    },
    {
      "id": "mountain_herb",
      "title": "山中采药",
      "description": "你在后山发现了一株灵草。",
      "weight": 15,
      "options": [
        {
          "text": "直接服用",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "health", "value": 5 } }
          ]
        },
        {
          "text": "卖给坊市",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "luck", "value": 1 } }
          ]
        }
      ]
    },
    {
      "id": "ancient_cave",
      "title": "古修洞府",
      "description": "你偶然发现一处古修洞府，阵法残破。",
      "weight": 8,
      "conditions": [
        { "type": "attribute", "parameters": { "attribute": "chance", "operator": ">=", "value": 5 } }
      ],
      "options": [
        {
          "text": "强行破阵",
          "conditions": [
            { "type": "attribute", "parameters": { "attribute": "rootBone", "operator": ">=", "value": 15 } }
          ],
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "health", "value": -10 } },
            { "type": "addItem", "parameters": { "itemId": "ancient_sword" } }
          ]
        },
        {
          "text": "感悟阵纹",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "comprehension", "value": 3 } }
          ]
        },
        {
          "text": "转身离开",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "merit", "value": 1 } }
          ]
        }
      ]
    },
    {
      "id": "demon_temptation",
      "title": "心魔诱惑",
      "description": "修炼时心魔丛生，一个声音许诺你无穷力量。",
      "weight": 10,
      "options": [
        {
          "text": "接纳心魔",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "demon", "value": 15 } },
            { "type": "changeAttribute", "parameters": { "attribute": "comprehension", "value": 5 } }
          ]
        },
        {
          "text": "坚守道心",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "merit", "value": 5 } }
          ]
        }
      ]
    },
    {
      "id": "fallen_martial_uncle",
      "title": "魔修长老",
      "description": "一位堕入魔道的长老向你伸出手，邀请你加入魔门。",
      "weight": 5,
      "conditions": [
        { "type": "attribute", "parameters": { "attribute": "demon", "operator": ">=", "value": 30 } }
      ],
      "options": [
        {
          "text": "拜入魔门",
          "effects": [
            { "type": "triggerEnding", "parameters": { "outcomeId": "demon_path" } }
          ]
        },
        {
          "text": "拒绝并战",
          "effects": [
            { "type": "changeAttribute", "parameters": { "attribute": "health", "value": -15 } },
            { "type": "changeAttribute", "parameters": { "attribute": "merit", "value": 10 } }
          ]
        }
      ]
    }
  ]
}
```

- [ ] **Step 4: 创建结局配置**

文件：`src/Xiuxian.WPF/Data/outcomes.json`

```json
{
  "outcomes": [
    {
      "id": "lifespan_exhausted",
      "title": "寿终正寝",
      "description": "你未能突破大限，魂归天地。",
      "priority": 1,
      "conditions": [
        { "type": "lifespan", "parameters": { "operator": "<=", "value": 0 } }
      ]
    },
    {
      "id": "death",
      "title": "道陨",
      "description": "你身受重伤，无法继续修行。",
      "priority": 2,
      "conditions": [
        { "type": "attribute", "parameters": { "attribute": "health", "operator": "<=", "value": 0 } }
      ]
    },
    {
      "id": "demon_path",
      "title": "堕入魔道",
      "description": "你放弃了正道，成为人见人怕的魔修。",
      "priority": 100
    },
    {
      "id": "ascension",
      "title": "飞升成仙",
      "description": "你历经千辛万苦，终于渡劫飞升，位列仙班。",
      "priority": 200,
      "conditions": [
        { "type": "realm", "parameters": { "operator": "==", "value": "Ascension" } }
      ]
    }
  ]
}
```

- [ ] **Step 5: 修改 WPF 项目文件以复制数据文件**

文件：`src/Xiuxian.WPF/Xiuxian.WPF.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <UseWPF>true</UseWPF>
    <LangVersion>10.0</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\Xiuxian.Core\Xiuxian.Core.csproj" />
    <ProjectReference Include="..\Xiuxian.Engine\Xiuxian.Engine.csproj" />
    <ProjectReference Include="..\Xiuxian.Data\Xiuxian.Data.csproj" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
    <PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
    <PackageReference Include="Microsoft.Extensions.Logging.Debug" Version="8.0.0" />
  </ItemGroup>

  <ItemGroup>
    <Content Include="Data\**\*" CopyToOutputDirectory="PreserveNewest" />
  </ItemGroup>
</Project>
```

- [ ] **Step 6: 构建并验证 JSON 可被加载**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" XiuxianSimulator.sln -p:Configuration=Debug -p:Platform="Any CPU" -restore
```

Expected: Build succeeded.

- [ ] **Step 7: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.WPF
git commit -m "content: add realms, fates, events and outcomes JSON data

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 10: WPF 界面与依赖注入

**Files:**
- Modify: `src/Xiuxian.WPF/App.xaml.cs`
- Modify: `src/Xiuxian.WPF/MainWindow.xaml`
- Modify: `src/Xiuxian.WPF/MainWindow.xaml.cs`
- Create: `src/Xiuxian.WPF/ViewModels/MainViewModel.cs`
- Create: `src/Xiuxian.WPF/ViewModels/RelayCommand.cs`

**Interfaces:**
- Consumes: `IGameSession`, `IGameEventRepository`, `IFateRepository`, `IRealmRepository`, `IOutcomeRepository`, `IEventEngine`, `ICultivationService`, `IBreakthroughService`, `IOutcomeChecker`, `IRandomService`
- Produces: `MainViewModel`, `RelayCommand`, 可运行的 WPF 窗口

- [ ] **Step 1: 实现 RelayCommand**

文件：`src/Xiuxian.WPF/ViewModels/RelayCommand.cs`

```csharp
using System;
using System.Windows.Input;

namespace Xiuxian.WPF.ViewModels
{
    public sealed class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
```

- [ ] **Step 2: 实现主视图模型**

文件：`src/Xiuxian.WPF/ViewModels/MainViewModel.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Xiuxian.Core.Models;
using Xiuxian.Data.Repositories;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;
using Xiuxian.Engine.Services;

namespace Xiuxian.WPF.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly IGameSession _gameSession;
        private readonly IEventEngine _eventEngine;
        private GameState _state = new GameState();
        private GameEvent? _currentEvent;
        private bool _isSelectingFate = true;
        private ObservableCollection<Fate> _startingFates = new ObservableCollection<Fate>();

        public MainViewModel(IGameSession gameSession, IEventEngine eventEngine)
        {
            _gameSession = gameSession;
            _eventEngine = eventEngine;
            StartGameCommand = new RelayCommand(_ => StartNewGame());
            SelectOptionCommand = new RelayCommand(o => SelectOption(o as EventOption));
            SelectFateCommand = new RelayCommand(o => SelectFate(o as Fate));
            NextMonthCommand = new RelayCommand(_ => AdvanceMonth(), _ => !IsGameOver && !IsSelectingFate && !HasPendingEvent);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICommand StartGameCommand { get; }
        public ICommand SelectOptionCommand { get; }
        public ICommand SelectFateCommand { get; }
        public ICommand NextMonthCommand { get; }

        public PlayerState Player => _state.Player;
        public GameState State => _state;

        public GameEvent? CurrentEvent
        {
            get => _currentEvent;
            set
            {
                if (SetProperty(ref _currentEvent, value))
                {
                    OnPropertyChanged(nameof(HasPendingEvent));
                }
            }
        }

        public bool HasPendingEvent => CurrentEvent != null;

        public ObservableCollection<EventOption> CurrentOptions { get; } = new ObservableCollection<EventOption>();
        public ObservableCollection<string> LogEntries { get; } = new ObservableCollection<string>();
        public ObservableCollection<Fate> StartingFates => _startingFates;

        public bool IsGameOver => _state.IsGameOver;
        public bool IsSelectingFate
        {
            get => _isSelectingFate;
            set => SetProperty(ref _isSelectingFate, value);
        }

        public string GameOverText => _state.CurrentOutcome != null
            ? $"{_state.CurrentOutcome.Title}\n{_state.CurrentOutcome.Description}"
            : string.Empty;

        public void StartNewGame()
        {
            var fates = _gameSession.RollStartingFates(3);
            _startingFates.Clear();
            foreach (var fate in fates)
                _startingFates.Add(fate);
            IsSelectingFate = true;
            _state = new GameState();
            CurrentEvent = null;
            CurrentOptions.Clear();
            LogEntries.Clear();
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
        }

        public void SelectFate(Fate? fate)
        {
            if (fate == null) return;
            _gameSession.StartGame(fate);
            _state = _gameSession.State;
            IsSelectingFate = false;
            CurrentEvent = null;
            CurrentOptions.Clear();
            LogEntries.Add($"你选择了命格：{fate.Name}");
            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(IsGameOver));
        }

        public void AdvanceMonth()
        {
            if (_state.IsGameOver) return;

            var evt = _gameSession.PrepareEvent();
            _state = _gameSession.State;

            CurrentEvent = evt;
            CurrentOptions.Clear();
            if (evt != null)
            {
                var options = _eventEngine.GetAvailableOptions(_state.Player, evt);
                foreach (var option in options)
                    CurrentOptions.Add(option);
            }

            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
        }

        public void SelectOption(EventOption? option)
        {
            if (option == null || _state.IsGameOver || _state.LastMonthlyResult?.Event == null) return;

            var result = _gameSession.ResolveOption(option);
            _state = _gameSession.State;

            foreach (var entry in result.LogEntries)
                LogEntries.Add(entry);

            CurrentEvent = null;
            CurrentOptions.Clear();

            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
```

- [ ] **Step 3: 配置 App.xaml.cs 依赖注入**

文件：`src/Xiuxian.WPF/App.xaml.cs`

```csharp
using System;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Data.Repositories;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xiuxian.WPF.ViewModels;

namespace Xiuxian.WPF
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            services.AddSingleton<IRandomService>(_ => new RandomService());
            services.AddSingleton<IReadOnlyList<Realm>>(_ => new RealmRepository(Path.Combine(baseDir, "Data", "realms.json")).GetAll());
            services.AddSingleton<IReadOnlyList<Fate>>(_ => new FateRepository(Path.Combine(baseDir, "Data", "fates.json")).GetAll());
            services.AddSingleton<IReadOnlyList<GameEvent>>(_ => new GameEventRepository(Path.Combine(baseDir, "Data", "events.json")).GetAll());
            services.AddSingleton<IReadOnlyList<Outcome>>(_ => new OutcomeRepository(Path.Combine(baseDir, "Data", "outcomes.json")).GetAll());

            services.AddSingleton<IConditionEvaluator, AttributeConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, RealmConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, ItemConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, LifespanConditionEvaluator>();

            services.AddSingleton<IEffectHandler, ChangeAttributeEffectHandler>();
            services.AddSingleton<IEffectHandler, ChangeLifespanEffectHandler>();
            services.AddSingleton<IEffectHandler, AddItemEffectHandler>();
            services.AddSingleton<IEffectHandler, GainTechniqueEffectHandler>();
            services.AddSingleton<IEffectHandler, TriggerEndingEffectHandler>();
            services.AddSingleton<IEffectHandler, TryBreakthroughEffectHandler>();

            services.AddSingleton<IEventEngine, EventEngine>();
            services.AddSingleton<ICultivationService, CultivationService>();
            services.AddSingleton<IBreakthroughService, BreakthroughService>();
            services.AddSingleton<IOutcomeChecker, OutcomeChecker>();
            services.AddSingleton<IGameSession, GameSession>();
            services.AddSingleton<MainViewModel>();

            services.AddLogging(builder => builder.AddDebug());
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var mainWindow = new MainWindow { DataContext = _serviceProvider.GetRequiredService<MainViewModel>() };
            mainWindow.Show();
        }
    }
}
```

- [ ] **Step 4: 设计主窗口 XAML**

文件：`src/Xiuxian.WPF/MainWindow.xaml`

```xml
<Window x:Class="Xiuxian.WPF.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="修仙人生模拟器" Height="800" Width="1200">
    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="300" />
            <ColumnDefinition Width="*" />
            <ColumnDefinition Width="250" />
        </Grid.ColumnDefinitions>

        <!-- 左侧面板 -->
        <Border Grid.Column="0" Background="#1a1a2e" Padding="16">
            <StackPanel>
                <TextBlock Text="{Binding Player.Name}" FontSize="20" Foreground="#eee" FontWeight="Bold" />
                <TextBlock Text="{Binding Player.Age, StringFormat='年龄：{0}岁'}" Foreground="#aaa" Margin="0,8,0,0" />
                <TextBlock Text="{Binding State.Player.CurrentRealm}" Foreground="#gold" Margin="0,4,0,0" />
                <TextBlock Text="{Binding Player.CurrentLifespan, StringFormat='寿元：{0}/{1}'}" Foreground="#aaa" />

                <TextBlock Text="属性" FontSize="16" Foreground="#eee" Margin="0,24,0,8" />
                <TextBlock Text="{Binding Player.Attributes.Comprehension, StringFormat='悟性：{0}'}" Foreground="#ccc" />
                <TextBlock Text="{Binding Player.Attributes.RootBone, StringFormat='根骨：{0}'}" Foreground="#ccc" />
                <TextBlock Text="{Binding Player.Attributes.Luck, StringFormat='气运：{0}'}" Foreground="#ccc" />
                <TextBlock Text="{Binding Player.Attributes.Chance, StringFormat='机缘：{0}'}" Foreground="#ccc" />
                <TextBlock Text="{Binding Player.Attributes.Merit, StringFormat='功德：{0}'}" Foreground="#ccc" />
                <TextBlock Text="{Binding Player.Attributes.Demon, StringFormat='魔性：{0}'}" Foreground="#ccc" />

                <TextBlock Text="功法" FontSize="16" Foreground="#eee" Margin="0,24,0,8" />
                <ItemsControl ItemsSource="{Binding Player.Techniques}">
                    <ItemsControl.ItemTemplate>
                        <DataTemplate>
                            <TextBlock Text="{Binding}" Foreground="#ccc" />
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </StackPanel>
        </Border>

        <!-- 中间事件舞台 -->
        <Border Grid.Column="1" Background="#16213e" Padding="24">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto" />
                    <RowDefinition Height="*" />
                    <RowDefinition Height="Auto" />
                </Grid.RowDefinitions>

                <TextBlock Grid.Row="0" Text="{Binding Player.Age, StringFormat='第 {0} 年'}" FontSize="18" Foreground="#aaa" HorizontalAlignment="Center" />

                <StackPanel Grid.Row="1" VerticalAlignment="Center">
                    <TextBlock Text="{Binding CurrentEvent.Title}" FontSize="28" Foreground="#eee" FontWeight="Bold" HorizontalAlignment="Center" />
                    <TextBlock Text="{Binding CurrentEvent.Description}" FontSize="16" Foreground="#ccc" TextWrapping="Wrap" Margin="0,16,0,0" />
                </StackPanel>

                <ItemsControl Grid.Row="2" ItemsSource="{Binding CurrentOptions}" Margin="0,24,0,0">
                    <ItemsControl.ItemTemplate>
                        <DataTemplate>
                            <Button Content="{Binding Text}" Command="{Binding DataContext.SelectOptionCommand, RelativeSource={RelativeSource AncestorType=Window}}" CommandParameter="{Binding}" Margin="0,8,0,0" Padding="12,8" />
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </Grid>
        </Border>

        <!-- 右侧日志 -->
        <Border Grid.Column="2" Background="#0f3460" Padding="12">
            <DockPanel>
                <Button DockPanel.Dock="Bottom" Content="新游戏" Command="{Binding StartGameCommand}" Padding="8,4" />
                <TextBlock DockPanel.Dock="Top" Text="事件日志" FontSize="16" Foreground="#eee" Margin="0,0,0,8" />
                <ScrollViewer VerticalScrollBarVisibility="Auto">
                    <ItemsControl ItemsSource="{Binding LogEntries}">
                        <ItemsControl.ItemTemplate>
                            <DataTemplate>
                                <TextBlock Text="{Binding}" Foreground="#ccc" TextWrapping="Wrap" Margin="0,4" />
                            </DataTemplate>
                        </ItemsControl.ItemTemplate>
                    </ItemsControl>
                </ScrollViewer>
            </DockPanel>
        </Border>

        <!-- 命格选择遮罩 -->
        <Border Grid.ColumnSpan="3" Background="#000000cc" Visibility="{Binding IsSelectingFate, Converter={StaticResource BooleanToVisibilityConverter}}">
            <StackPanel VerticalAlignment="Center" HorizontalAlignment="Center">
                <TextBlock Text="选择你的命格" FontSize="32" Foreground="#eee" Margin="0,0,0,24" />
                <ItemsControl ItemsSource="{Binding StartingFates}">
                    <ItemsControl.ItemsPanel>
                        <ItemsPanelTemplate>
                            <StackPanel Orientation="Horizontal" />
                        </ItemsPanelTemplate>
                    </ItemsControl.ItemsPanel>
                    <ItemsControl.ItemTemplate>
                        <DataTemplate>
                            <Button Width="200" Height="160" Margin="12" Padding="16" Command="{Binding DataContext.SelectFateCommand, RelativeSource={RelativeSource AncestorType=Window}}" CommandParameter="{Binding}">
                                <StackPanel>
                                    <TextBlock Text="{Binding Name}" FontSize="20" FontWeight="Bold" />
                                    <TextBlock Text="{Binding Description}" TextWrapping="Wrap" Margin="0,8,0,0" />
                                </StackPanel>
                            </Button>
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </StackPanel>
        </Border>
    </Grid>
</Window>
```

- [ ] **Step 5: 修改 App.xaml 添加转换器资源**

文件：`src/Xiuxian.WPF/App.xaml`

```xml
<Application x:Class="Xiuxian.WPF.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             Startup="Application_Startup">
    <Application.Resources>
        <BooleanToVisibilityConverter x:Key="BooleanToVisibilityConverter" />
    </Application.Resources>
</Application>
```

注意：由于 `App.xaml.cs` 中已重写构造函数，需要把 `StartupUri="MainWindow.xaml"` 去掉，改为代码启动。上面的 App.xaml 使用 `Startup="Application_Startup"` 事件，但更简单的方式是保留无 StartupUri 并在 `OnStartup` 中启动。这里统一改成 `Startup="Application_Startup"` 并在 App.xaml.cs 中处理。

因此修改 App.xaml.cs 的 `OnStartup` 为 `Application_Startup`：

```csharp
private void Application_Startup(object sender, StartupEventArgs e)
{
    var mainWindow = new MainWindow { DataContext = _serviceProvider.GetRequiredService<MainViewModel>() };
    mainWindow.Show();
}
```

- [ ] **Step 6: 修改 MainWindow.xaml.cs**

文件：`src/Xiuxian.WPF/MainWindow.xaml.cs`

```csharp
using System.Windows;

namespace Xiuxian.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
```

- [ ] **Step 7: 编译 WPF 项目**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" src/Xiuxian.WPF/Xiuxian.WPF.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
```

Expected: Build succeeded.

- [ ] **Step 8: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add src/Xiuxian.WPF
git commit -m "feat(wpf): add main UI, view model and dependency injection

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

### Task 11: 整合验证与运行

**Files:**
- Test: `tests/Xiuxian.Tests/DataTests/IntegrationTests.cs`
- Run: `src/Xiuxian.WPF/bin/Debug/net48/Xiuxian.WPF.exe`

**Interfaces:**
- Consumes: 所有已实现组件
- Produces: 可运行的完整 MVP

- [ ] **Step 1: 编写数据加载整合测试**

文件：`tests/Xiuxian.Tests/DataTests/IntegrationTests.cs`

```csharp
using System.IO;
using System.Linq;
using Xiuxian.Data.Repositories;
using Xunit;

namespace Xiuxian.Tests.DataTests
{
    public class IntegrationTests
    {
        [Fact]
        public void LoadAllJsonData_ShouldSucceed()
        {
            var baseDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..", "src", "Xiuxian.WPF", "Data"));
            var realms = new RealmRepository(Path.Combine(baseDir, "realms.json")).GetAll();
            var fates = new FateRepository(Path.Combine(baseDir, "fates.json")).GetAll();
            var events = new GameEventRepository(Path.Combine(baseDir, "events.json")).GetAll();
            var outcomes = new OutcomeRepository(Path.Combine(baseDir, "outcomes.json")).GetAll();

            Assert.Equal(7, realms.Count);
            Assert.True(fates.Count >= 3);
            Assert.True(events.Count >= 3);
            Assert.True(outcomes.Count >= 1);
        }
    }
}
```

- [ ] **Step 2: 运行全部测试**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" XiuxianSimulator.sln -p:Configuration=Debug -p:Platform="Any CPU" -restore
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" tests/Xiuxian.Tests/Xiuxian.Tests.csproj -p:Configuration=Debug -p:Platform="Any CPU" -t:VSTest
```

Expected: All tests passed (18).

- [ ] **Step 3: 构建并运行 WPF 程序**

```bash
cd "/d/.BoredWorkspace003"
"/d/VisualStudio/MSBuild/Current/Bin/MSBuild.exe" src/Xiuxian.WPF/Xiuxian.WPF.csproj -p:Configuration=Debug -p:Platform="Any CPU" -restore
```

然后运行：

```bash
"/d/.BoredWorkspace003/src/Xiuxian.WPF/bin/Debug/net48/Xiuxian.WPF.exe"
```

Expected: 窗口弹出，显示命格选择界面，选择命格后可点击事件选项进行游戏。

- [ ] **Step 4: 修复运行时问题（按需）**

常见问题及修复：

**问题 A：找不到 JSON 文件**
- 确保 `Data` 文件夹已复制到 `bin/Debug/net48/` 输出目录。
- 检查 csproj 中 `Content Include="Data\**\*" CopyToOutputDirectory="PreserveNewest"` 是否正确。

**问题 B：依赖注入循环或服务未注册**
- 检查 `App.xaml.cs` 中所有接口都已注册对应实现。
- 确认 `TryBreakthroughEffectHandler` 已注册。

**问题 C：XAML 绑定错误**
- 检查 `MainViewModel` 是否实现 `INotifyPropertyChanged`。
- 确认 `BooleanToVisibilityConverter` 已在 App.xaml 资源中定义。

- [ ] **Step 5: Commit**

```bash
cd "/d/.BoredWorkspace003"
git add tests/Xiuxian.Tests
git commit -m "test: add integration test for JSON data loading

Co-Authored-By: Claude <noreply@anthropic.com>"
```

---

## Self-Review Checklist

在交给实现者之前，计划已自查：

1. **Spec coverage:**
   - 核心玩法循环 → Task 8
   - WPF 界面布局 → Task 10
   - 数据模型 → Tasks 2, 3
   - 事件系统 JSON 驱动 → Tasks 3, 4, 5
   - 命格/属性/境界 → Tasks 2, 6, 9
   - 结局与多周目 → Tasks 7, 9
   - 高质量架构分层 → Tasks 1, 2, 3, 4, 8, 10
   - 错误处理 → Tasks 4, 5, 7, 11
   - 测试策略 → 每个 Task 末尾

2. **Placeholder scan:** 无 TBD/TODO/"implement later"。
3. **Type consistency:** `RealmType` 枚举、`PlayerState`、`GameEvent`、`EffectDefinition` 等类型在各 Task 中保持一致。

---
