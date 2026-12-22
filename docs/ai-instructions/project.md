# TuringMachineViewer の構成と検証

[ルートの作業指示](../../AGENTS.md)で共通版を選ぶ。変更前に、対象のプロジェクトファイルで参照関係とコンパイル対象を確認する。

## 本体と利用側

[TuringMachineViewer.sln](../../TuringMachineViewer.sln) には次の4プロジェクトが含まれる。

| 対象 | 役割と確認点 |
| --- | --- |
| [TuringMachine](../../TuringMachine/TuringMachine.csproj) | 共通ライブラリ。対象は `netstandard2.0`。公開契約を変更するときは下記3プロジェクトの利用箇所を確認する。 |
| [TuringMachineTest](../../TuringMachineTest/TuringMachineTest.csproj) | 本体の xUnit テスト。`netcoreapp3.1` を対象とし、[加算と乗算のテスト](../../TuringMachineTest/TuringMachineのテスト.cs)がある。 |
| [Console](../../Console/Console.csproj) | `netcoreapp3.1` のコンソールアプリ。入出力を変更した場合は実際の入力と表示も確認する。 |
| [Uwp](../../Uwp/Uwp.csproj) | Windows アプリ。既定は x86。ビューの変更では、プロジェクトが参照する `Uwp/SymbolViewModel.cs` と `Uwp/TuringMachineViewModel.cs` を確認する。`Uwp/ViewModels/` の同名ファイルはコンパイル対象外。 |

本体の変更では、リポジトリ直下から次のコマンドで対象を絞れる。テストの実行には対象ランタイムが必要。復元や起動に失敗した場合は、テストで観測した失敗と区別する。

```powershell
dotnet build TuringMachine/TuringMachine.csproj
dotnet test TuringMachineTest/TuringMachineTest.csproj
```

UWP に影響する場合は Visual Studio の Windows XAML 用 MSBuild ターゲットと Windows SDK を確認し、UWP を含めて検証する。対象 SDK は `10.0.18362.0`、最小バージョンは `10.0.17763.0`。

## Unity

Unity はルートのソリューションとは別に扱う。[ProjectVersion.txt](../../Unity/ProjectSettings/ProjectVersion.txt) の指定は `5.6.0f3`。[Machine.unity](../../Unity/Assets/Machine.unity) を変更したら Unity 側でシーンを確認する。`Unity/Library/` には追跡済みのファイルがあるため、エディター起動前後の差分を照合し、無関係な再生成物を含めない。
