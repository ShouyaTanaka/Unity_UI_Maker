# Unity UI Maker

ソシャゲ向けの UI を組みやすくするための最小 UI 基盤です。  
以下のライブラリ利用を前提にしています。

- UniRx
- UniTask
- UniTLib
- DOTween

## 含まれる基盤

- `UIManager`: Window / Modal の表示制御、Back 操作、排他制御
- `UIFactory` + `UIRegistry`: `UIElementId` と Prefab の対応管理
- `UIView` / `UIWindow` / `UIModal`: 共通ライフサイクル
- `UIAnimationPreset`: フェード・ポップアップなどの共通演出
- `CurrencyStateService` + `CurrencyWidget`: 所持通貨のリアクティブ表示
- `SafeButton`, `ConfirmModal`, `ToastOverlay`, `LoadingOverlay`: 再利用コンポーネント

## セットアップ手順

1. `UIRegistry` ScriptableObject を作成し、`UIElementId` ごとに Prefab を設定する
2. シーンに `UIManager` を配置し、`windowRoot` / `modalRoot` / `registry` を設定する
3. 通貨表示が必要なシーンに `CurrencyStateService` と `CurrencyWidget` を配置する
4. ボタン連打防止が必要な箇所で `SafeButton` を利用する
5. 確認ダイアログは `ConfirmModal` を `ShowModalAsync` 経由で表示する

## 基本利用フロー

- Window 表示: `UIManager.OpenWindowAsync(UIElementId.XXX)`
- Back 操作: `UIManager.BackAsync()`
- Modal 表示: `UIManager.ShowModalAsync<ConfirmModal>(UIElementId.ConfirmModal)`
- 通貨更新: `CurrencyStateService.AddCoin(int delta)` などを呼ぶ
