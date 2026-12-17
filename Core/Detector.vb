Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

' テキスト内の個人情報・秘密情報らしき文字列の検出とマスク適用。
' 注意: 検出は完全ではありません。貼り付け前の最終確認は利用者が行う前提です。
' 外部送信は一切行いません(すべてローカル処理)。
Public Module Detector

    Private Class Rule
        Public Property Category As String
        Public Property Pattern As String
        Public Property Priority As Integer
        ' 値部分だけをマスクしたい場合のキャプチャグループ名(空なら全体)
        Public Property ValueGroup As String = ""
        Public Property Validator As Func(Of String, Boolean)
    End Class

    Private ReadOnly Rules As Rule() = {
        New Rule With {.Category = Categories.PrivateKey, .Priority = 5,
            .Pattern = "-----BEGIN [A-Z ]*PRIVATE KEY-----"},
        New Rule With {.Category = Categories.ApiKey, .Priority = 10,
            .Pattern = "\beyJ[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{4,}\b"},
        New Rule With {.Category = Categories.ApiKey, .Priority = 10,
            .Pattern = "\b(?:sk-[A-Za-z0-9_-]{16,}|ghp_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|AKIA[0-9A-Z]{16}|xox[baprs]-[A-Za-z0-9-]{10,}|AIza[A-Za-z0-9_-]{20,}|glpat-[A-Za-z0-9_-]{16,})\b"},
        New Rule With {.Category = Categories.SecretValue, .Priority = 12, .ValueGroup = "v",
            .Pattern = "(?i)\b(?:password|passwd|pwd|api[_-]?key|secret|token|access[_-]?key|auth)\b\s*[:=]\s*[""']?(?<v>[^\s""',;]{4,})"},
        New Rule With {.Category = Categories.ApiKey, .Priority = 12, .ValueGroup = "v",
            .Pattern = "(?i)\bBearer\s+(?<v>[A-Za-z0-9._-]{12,})"},
        New Rule With {.Category = Categories.UrlCredential, .Priority = 15, .ValueGroup = "v",
            .Pattern = "(?i)\bhttps?://(?<v>[^/\s:@]+:[^/\s@]+)@"},
        New Rule With {.Category = Categories.Email, .Priority = 20,
            .Pattern = "\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b"},
        New Rule With {.Category = Categories.CreditCard, .Priority = 25,
            .Pattern = "\b\d(?:[ -]?\d){12,18}\b",
            .Validator = AddressOf IsValidCardNumber},
        New Rule With {.Category = Categories.Phone, .Priority = 30,
            .Pattern = "(?:\+81[-\s]?|0)(?:\d{1,4}[-\s]\d{1,4}[-\s]\d{4}|\d{9,10})\b",
            .Validator = AddressOf IsValidPhone},
        New Rule With {.Category = Categories.IpAddress, .Priority = 35,
            .Pattern = "\b\d{1,3}(?:\.\d{1,3}){3}\b",
            .Validator = AddressOf IsValidIpv4},
        New Rule With {.Category = Categories.WindowsPath, .Priority = 40,
            .Pattern = "(?:[A-Za-z]:\\|\\\\)[^\s""'<>|*?]+"},
        New Rule With {.Category = Categories.WindowsPath, .Priority = 41,
            .Pattern = "(?:/home|/Users)/[^\s""'<>|]+"}
    }

    Public Function Detect(text As String) As List(Of Detection)
        Dim found As New List(Of Detection)()
        If String.IsNullOrEmpty(text) Then Return found
        For Each rule In Rules
            Dim rx As New Regex(rule.Pattern, RegexOptions.None, TimeSpan.FromSeconds(2))
            For Each m As Match In rx.Matches(text)
                Dim start = m.Index
                Dim value = m.Value
                If rule.ValueGroup <> "" Then
                    Dim g = m.Groups(rule.ValueGroup)
                    If Not g.Success Then Continue For
                    start = g.Index
                    value = g.Value
                End If
                ' パス末尾の句読点・括弧は含めない
                If rule.Category = Categories.WindowsPath Then
                    value = value.TrimEnd("。"c, "、"c, ")"c, "]"c, "」"c, "."c, ","c)
                    If value.Length < 4 Then Continue For
                End If
                If rule.Validator IsNot Nothing AndAlso Not rule.Validator(value) Then Continue For
                found.Add(New Detection With {
                    .Category = rule.Category, .StartIndex = start,
                    .Length = value.Length, .Text = value, .Priority = rule.Priority})
            Next
        Next
        Return ResolveOverlaps(found)
    End Function

    ' 重なる検出は優先度(小さい順)→長い順で残し、開始位置順に並べる。
    Public Function ResolveOverlaps(found As List(Of Detection)) As List(Of Detection)
        Dim sorted = found.OrderBy(Function(d) d.Priority).
                           ThenByDescending(Function(d) d.Length).
                           ThenBy(Function(d) d.StartIndex).ToList()
        Dim kept As New List(Of Detection)()
        For Each d In sorted
            Dim overlaps = kept.Any(Function(k) d.StartIndex < k.EndIndex AndAlso k.StartIndex < d.EndIndex)
            If Not overlaps Then kept.Add(d)
        Next
        Return kept.OrderBy(Function(d) d.StartIndex).ToList()
    End Function

    Public Function ReplacementFor(d As Detection, style As MaskStyle) As String
        Select Case style
            Case MaskStyle.Asterisk
                Return "********"
            Case MaskStyle.Dummy
                Select Case d.Category
                    Case Categories.Email : Return "user@example.com"
                    Case Categories.Phone : Return "090-0000-0000"
                    Case Categories.IpAddress : Return "192.0.2.1"
                    Case Categories.CreditCard : Return "0000-0000-0000-0000"
                    Case Categories.WindowsPath : Return "C:\Users\user\file.txt"
                    Case Categories.UrlCredential : Return "user:password"
                    Case Categories.PrivateKey : Return "[秘密鍵は省略]"
                    Case Else : Return "dummy-secret-value"
                End Select
            Case Else
                Return "[" & d.Category & "]"
        End Select
    End Function

    ' 元テキストは変更せず、マスク済みの新しい文字列を返す。
    Public Function ApplyMask(text As String, detections As List(Of Detection), style As MaskStyle) As String
        If String.IsNullOrEmpty(text) OrElse detections Is Nothing OrElse detections.Count = 0 Then
            Return If(text, "")
        End If
        Dim sb As New StringBuilder()
        Dim pos = 0
        For Each d In detections.OrderBy(Function(x) x.StartIndex)
            If d.StartIndex < pos Then Continue For
            sb.Append(text, pos, d.StartIndex - pos)
            sb.Append(ReplacementFor(d, style))
            pos = d.EndIndex
        Next
        sb.Append(text, pos, text.Length - pos)
        Return sb.ToString()
    End Function

    Public Function CountByCategory(detections As List(Of Detection)) As Dictionary(Of String, Integer)
        Dim counts As New Dictionary(Of String, Integer)()
        For Each d In detections
            Dim c As Integer
            counts.TryGetValue(d.Category, c)
            counts(d.Category) = c + 1
        Next
        Return counts
    End Function

    Private Function IsValidIpv4(value As String) As Boolean
        Dim parts = value.Split("."c)
        If parts.Length <> 4 Then Return False
        For Each p In parts
            Dim n As Integer
            If Not Integer.TryParse(p, n) OrElse n < 0 OrElse n > 255 Then Return False
            If p.Length > 1 AndAlso p.StartsWith("0") Then Return False
        Next
        Return True
    End Function

    Private Function IsValidCardNumber(value As String) As Boolean
        Dim digits = New String(value.Where(Function(c) Char.IsDigit(c)).ToArray())
        If digits.Length < 13 OrElse digits.Length > 19 Then Return False
        ' Luhnチェック(日付や電話番号等の誤検出を減らす)
        Dim sum = 0
        Dim alt = False
        For i = digits.Length - 1 To 0 Step -1
            Dim n = AscW(digits(i)) - AscW("0"c)
            If alt Then
                n *= 2
                If n > 9 Then n -= 9
            End If
            sum += n
            alt = Not alt
        Next
        Return sum Mod 10 = 0
    End Function

    Private Function IsValidPhone(value As String) As Boolean
        Dim digits = New String(value.Where(Function(c) Char.IsDigit(c)).ToArray())
        If value.StartsWith("+81") Then Return digits.Length >= 11 AndAlso digits.Length <= 12
        Return digits.Length = 10 OrElse digits.Length = 11
    End Function
End Module
