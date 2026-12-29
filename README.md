# AIに貼る前マスク工房(無料版)

[![License: GPL-3.0](https://img.shields.io/badge/license-GPL--3.0-blue.svg)](LICENSE)
[![BOOTH](https://img.shields.io/badge/BOOTH-%E6%9C%89%E6%96%99%E7%89%88%20980%E5%86%86-fc4d50.svg)](https://booth.pm/ja/items/9425196?utm_source=github&utm_medium=readme&utm_campaign=aimask)

カスタム検出ルール・置換スタイル選択・ファイル一括処理・検出レポート出力の有料版 (980円) は [BOOTH](https://booth.pm/ja/items/9425196?utm_source=github&utm_medium=readme&utm_campaign=aimask) で販売中です。

AIチャットや掲示板・問い合わせフォーム等にテキストを貼る前に、メールアドレス、
電話番号、APIキー/トークンらしき文字列、ファイルパス、IPアドレス、
クレジットカード番号らしき数字列等を検出して伏せてからコピーできるWindowsツールです。

## 無料版の機能
- 貼り付けたテキストの検出(検出箇所のハイライト+一覧表示)
- マスク済みプレビュー確認後にコピー(元のテキストは変更しません)
- 外部送信なし(すべてローカル処理)

## 注意
検出は完全ではありません。すべての個人情報・秘密情報を検出できる保証はないため、
コピー・貼り付け前にプレビューを必ず目視確認してください。

## 動作環境
- Windows 10/11(64bit)
- .NET 10 Desktop Runtime(x64)

## 有料版との違い
有料版ではカスタム検出ルール(正規表現/固定文字列)、置換スタイル選択
(種類ラベル/伏せ字/ダミー置換)、テキストファイル一括処理、検出レポート出力が使えます。

## ライセンス
GPL-3.0(LICENSE参照)。外部ライブラリは使用していません(THIRD_PARTY_NOTICES.md参照)。

## 開発
VB.NET / net10.0-windows / WinForms。`--selftest [出力フォルダ]` で
ダミー文字列を使った自動検証を実行できます。
