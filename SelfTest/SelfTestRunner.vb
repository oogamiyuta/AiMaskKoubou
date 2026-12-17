Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text

' --selftest: ダミー文字列で検出・マスクを検証する。実在の秘密情報は使わない。
Public Module SelfTestRunner
    Private _pass As Integer
    Private _fail As Integer
    Private ReadOnly _lines As New List(Of String)()

    Private Sub Check(name As String, ok As Boolean, detail As String)
        If ok Then _pass += 1 Else _fail += 1
        _lines.Add(If(ok, "PASS", "FAIL") & ": " & name & If(detail = "", "", " (" & detail & ")"))
    End Sub

    Private Function HasCategory(dets As List(Of Detection), cat As String) As Boolean
        Return dets.Any(Function(d) d.Category = cat)
    End Function

    Public Function Run(outDir As String) As Integer
        _pass = 0 : _fail = 0 : _lines.Clear()
        Try
            Dim sample = TestDataFactory.SampleText()
            Dim dets = Detector.Detect(sample)
            Check("メールアドレス検出", HasCategory(dets, Categories.Email), dets.Count & "件")
            Check("電話番号検出", HasCategory(dets, Categories.Phone), "")
            Check("ファイルパス検出", HasCategory(dets, Categories.WindowsPath), "")
            Check("IPアドレス検出", HasCategory(dets, Categories.IpAddress), "")
            Check("APIキー検出", HasCategory(dets, Categories.ApiKey), "")
            Check("password値検出", HasCategory(dets, Categories.SecretValue), "")
            Check("カード番号検出(Luhn合格)", HasCategory(dets, Categories.CreditCard), "")

            Dim masked = Detector.ApplyMask(sample, dets, MaskStyle.Label)
            Check("マスク後に元のメールが残らない", Not masked.Contains("taro.yamada@example.co.jp"), "")
            Check("マスク後に元の電話が残らない", Not masked.Contains("090-1234-5678"), "")
            Check("マスク後に元のキーが残らない", Not masked.Contains("sk-dummy1234567890abcdef"), "")
            Check("マスク後に元のパスワードが残らない", Not masked.Contains("dummyPass123"), "")
            Check("通常文は保持される", masked.Contains("エラー相談です"), "")
            Check("元テキストは不変更", sample.Contains("taro.yamada@example.co.jp"), "")

            Dim gh = Detector.Detect("token is ghp_dummyDummyDummyDummy1234 ok")
            Check("GitHubトークンらしき文字列検出", HasCategory(gh, Categories.ApiKey), "")
            Dim jwt = Detector.Detect("jwt: eyJdummyheader1.eyJdummypayload2.dummysig3")
            Check("JWTらしき文字列検出", HasCategory(jwt, Categories.ApiKey), "")
            Dim url = Detector.Detect("see https://dummyuser:dummypass@example.com/path")
            Check("URL内認証情報検出", HasCategory(url, Categories.UrlCredential), "")
            Dim badIp = Detector.Detect("version 999.999.999.999 and date 2026-12-18")
            Check("不正IP・日付は誤検出しない", badIp.Count = 0, badIp.Count & "件")
            Dim badCard = Detector.Detect("number 4111-1111-1111-1112 end")
            Check("Luhn不合格はカード扱いしない", Not HasCategory(badCard, Categories.CreditCard), "")
            Check("空文字は検出0件", Detector.Detect("").Count = 0, "")
            Check("通常文のみは検出0件", Detector.Detect("今日は良い天気ですね。明日も晴れるでしょう。").Count = 0, "")

            Dim asterisk = Detector.ApplyMask(sample, dets, MaskStyle.Asterisk)
            Check("伏せ字スタイル", asterisk.Contains("********") AndAlso Not asterisk.Contains("090-1234-5678"), "")
            Dim dummy = Detector.ApplyMask(sample, dets, MaskStyle.Dummy)
            Check("ダミー置換スタイル", dummy.Contains("user@example.com") AndAlso Not dummy.Contains("taro.yamada"), "")
        Catch ex As Exception
            Check("例外なし", False, ex.Message)
        End Try

        _lines.Insert(0, "AIに貼る前マスク工房(無料版) selftest: " & _pass & "/" & (_pass + _fail) & " 合格")
        Try
            Directory.CreateDirectory(outDir)
            File.WriteAllLines(Path.Combine(outDir, "selftest-report.txt"), _lines, New UTF8Encoding(False))
        Catch
            ' レポート保存失敗でも終了コードで合否を返す
        End Try
        For Each line In _lines
            Console.WriteLine(line)
        Next
        Return If(_fail = 0, 0, 1)
    End Function
End Module
