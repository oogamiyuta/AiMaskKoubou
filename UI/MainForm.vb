Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

' 無料版画面: 貼り付け→検出(ハイライト+一覧)→プレビュー→マスク済みコピー。
' 元テキストは変更しない。外部送信なし。
Public Class MainForm
    Inherits Form

    Private ReadOnly _input As New RichTextBox()
    Private ReadOnly _preview As New TextBox()
    Private ReadOnly _list As New ListView()
    Private ReadOnly _status As New Label()
    Private ReadOnly _copyButton As New Button()
    Private _detections As New List(Of Detection)()
    Private _maskedText As String = ""

    Public Sub New()
        Text = "AIに貼る前マスク工房(無料版)"
        Width = 1080
        Height = 740
        MinimumSize = New Size(860, 560)
        StartPosition = FormStartPosition.CenterScreen
        Font = New Font("Yu Gothic UI", 9.5F)

        Dim note As New Label With {
            .Text = "AIチャット等に貼る前に、メールアドレス・電話番号・APIキー・パス等を検出して伏せます。" &
                    "検出は完全ではありません。コピー前にプレビューを必ず目視確認してください。外部送信は行いません。",
            .Dock = DockStyle.Top, .Height = 36, .Padding = New Padding(8, 6, 8, 0)}

        Dim toolbar As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 42, .Padding = New Padding(6)}
        Dim detectButton As New Button With {.Text = "検出する", .Width = 110, .Height = 30}
        AddHandler detectButton.Click, Sub(s, e) RunDetect()
        Dim sampleButton As New Button With {.Text = "サンプル入力", .Width = 110, .Height = 30}
        AddHandler sampleButton.Click, Sub(s, e)
                                           _input.Text = TestDataFactory.SampleText()
                                           RunDetect()
                                       End Sub
        Dim clearButton As New Button With {.Text = "クリア", .Width = 90, .Height = 30}
        AddHandler clearButton.Click, Sub(s, e)
                                          _input.Clear()
                                          _preview.Clear()
                                          _list.Items.Clear()
                                          _detections = New List(Of Detection)()
                                          _maskedText = ""
                                          _copyButton.Enabled = False
                                          _status.Text = "入力を貼り付けて「検出する」を押してください。"
                                      End Sub
        _copyButton.Text = "マスク済みをコピー"
        _copyButton.Width = 160
        _copyButton.Height = 30
        _copyButton.Enabled = False
        AddHandler _copyButton.Click, Sub(s, e)
                                          If _maskedText <> "" Then
                                              Clipboard.SetText(_maskedText)
                                              _status.Text = "マスク済みテキストをコピーしました。貼る前に内容をもう一度確認してください。"
                                          End If
                                      End Sub
        toolbar.Controls.AddRange({detectButton, sampleButton, clearButton, _copyButton})

        _status.Dock = DockStyle.Bottom
        _status.Height = 26
        _status.Padding = New Padding(8, 4, 8, 0)
        _status.Text = "入力を貼り付けて「検出する」を押してください。"

        Dim split As New SplitContainer With {.Dock = DockStyle.Fill, .Orientation = Orientation.Vertical}
        Dim leftPanel As New Panel With {.Dock = DockStyle.Fill}
        Dim leftLabel As New Label With {.Text = "元のテキスト(ここに貼り付け)", .Dock = DockStyle.Top, .Height = 22}
        _input.Dock = DockStyle.Fill
        _input.AcceptsTab = True
        _input.Font = New Font("Consolas", 10.0F)
        leftPanel.Controls.Add(_input)
        leftPanel.Controls.Add(leftLabel)

        Dim rightSplit As New SplitContainer With {.Dock = DockStyle.Fill, .Orientation = Orientation.Horizontal}
        Dim listPanel As New Panel With {.Dock = DockStyle.Fill}
        Dim listLabel As New Label With {.Text = "検出箇所の一覧", .Dock = DockStyle.Top, .Height = 22}
        _list.Dock = DockStyle.Fill
        _list.View = View.Details
        _list.FullRowSelect = True
        _list.Columns.Add("種類", 150)
        _list.Columns.Add("位置", 60)
        _list.Columns.Add("検出箇所", 260)
        listPanel.Controls.Add(_list)
        listPanel.Controls.Add(listLabel)

        Dim previewPanel As New Panel With {.Dock = DockStyle.Fill}
        Dim previewLabel As New Label With {.Text = "マスク済みプレビュー(コピーされる内容)", .Dock = DockStyle.Top, .Height = 22}
        _preview.Dock = DockStyle.Fill
        _preview.Multiline = True
        _preview.ReadOnly = True
        _preview.ScrollBars = ScrollBars.Vertical
        _preview.Font = New Font("Consolas", 10.0F)
        previewPanel.Controls.Add(_preview)
        previewPanel.Controls.Add(previewLabel)

        rightSplit.Panel1.Controls.Add(listPanel)
        rightSplit.Panel2.Controls.Add(previewPanel)
        split.Panel1.Controls.Add(leftPanel)
        split.Panel2.Controls.Add(rightSplit)

        Controls.Add(split)
        Controls.Add(_status)
        Controls.Add(toolbar)
        Controls.Add(note)
        AddHandler Shown, Sub(s, e)
                              split.SplitterDistance = CInt(Width * 0.46)
                              rightSplit.SplitterDistance = CInt(Height * 0.34)
                          End Sub
    End Sub

    Public Sub LoadDemo()
        _input.Text = TestDataFactory.SampleText()
        RunDetect()
    End Sub

    Private Sub RunDetect()
        Dim text = _input.Text
        _detections = Detector.Detect(text)
        _maskedText = Detector.ApplyMask(text, _detections, MaskStyle.Label)
        _preview.Text = _maskedText

        ' ハイライト(元のテキスト自体は変更しない)
        _input.SelectAll()
        _input.SelectionBackColor = _input.BackColor
        For Each d In _detections
            _input.Select(d.StartIndex, d.Length)
            _input.SelectionBackColor = Color.LightYellow
        Next
        _input.Select(0, 0)

        _list.Items.Clear()
        For Each d In _detections
            Dim item As New ListViewItem(d.Category)
            item.SubItems.Add((d.StartIndex + 1).ToString())
            item.SubItems.Add(If(d.Text.Length > 48, d.Text.Substring(0, 48) & "…", d.Text))
            _list.Items.Add(item)
        Next
        _copyButton.Enabled = text.Length > 0
        If _detections.Count = 0 Then
            _status.Text = "検出箇所はありませんでした。ただし検出は完全ではないため、貼る前に目視確認してください。"
        Else
            _status.Text = _detections.Count & "件検出しました。プレビューを確認してから「マスク済みをコピー」を押してください。"
        End If
    End Sub
End Class
