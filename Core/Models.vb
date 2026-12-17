Imports System.Collections.Generic

' 検出結果1件。Textは元の文字列(画面表示用)。レポート等へは出力しないこと。
Public Class Detection
    Public Property Category As String = ""
    Public Property StartIndex As Integer
    Public Property Length As Integer
    Public Property Text As String = ""
    ' 小さいほど優先(重なり解決用)
    Public Property Priority As Integer = 50
    Public ReadOnly Property EndIndex As Integer
        Get
            Return StartIndex + Length
        End Get
    End Property
End Class

Public Enum MaskStyle
    ' [メールアドレス] のような種類ラベル
    Label
    ' ******** のような伏せ字(長さは固定8文字)
    Asterisk
    ' example@example.com のようなダミー値へ置換
    Dummy
End Enum

Public Module Categories
    Public Const Email As String = "メールアドレス"
    Public Const Phone As String = "電話番号"
    Public Const ApiKey As String = "APIキー/トークン"
    Public Const SecretValue As String = "秘密情報の値"
    Public Const WindowsPath As String = "ファイルパス"
    Public Const IpAddress As String = "IPアドレス"
    Public Const CreditCard As String = "カード番号らしき数字列"
    Public Const UrlCredential As String = "URL内の認証情報"
    Public Const PrivateKey As String = "秘密鍵らしき文字列"
End Module
