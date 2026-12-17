# XamDataGrid 列の表示順序を取得

XamDataGrid の列の、実行時の表示順序を取得するサンプルです。
列はユーザー操作で並べ替えられるため、`Field` の `ActualPosition.Column` を参照して、実際に表示されている位置を調べます。
ボタンを押すと、すべての `Field` について列名と位置のインデックスをコンソールに出力します。

詳しい解説は、KB 記事「[XamDataGrid 列の表示順序を取得](https://kb.jp.infragistics.com/?p=1606)」を参照してください。

## ポイント

- [MainWindow.xaml.cs](XamDataGrid_ActualPosition_CS/MainWindow.xaml.cs): ボタンのクリックで、`FieldLayouts[0].Fields` の各 `Field` から `ActualPosition.Column` を取り出して出力しています。
- [MainWindow.xaml](XamDataGrid_ActualPosition_CS/MainWindow.xaml): `AutoGenerateFields="False"` にして、ID、Title、Due、IsCompleted の 4 つの `Field` を定義しています。

## 実行方法

Visual Studio でソリューション `XamDataGrid_ActualPosition_CS.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.5 で、Infragistics WPF 19.1 のアセンブリ (`InfragisticsWPF4.*`) を参照しています。Infragistics のアセンブリはリポジトリに含めていないため、Ultimate UI for WPF をインストールするなどして、参照を解決してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
