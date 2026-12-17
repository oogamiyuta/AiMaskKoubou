' ダミー文字列のみ(実在の個人情報・秘密情報は使わない)。
Public Module TestDataFactory
    Public Function SampleText() As String
        Return "エラー相談です。連絡先は taro.yamada@example.co.jp、電話は 090-1234-5678 です。" & vbCrLf &
               "設定ファイルは C:\Users\taro\Documents\config.txt にあります。" & vbCrLf &
               "サーバーは 192.168.1.20 で、api_key = sk-dummy1234567890abcdef です。" & vbCrLf &
               "password: dummyPass123 と書かれていました。カードは 4111-1111-1111-1111 です。"
    End Function
End Module
