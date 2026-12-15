Imports System.Data.SQLite

Public Module Module_AmThanh
    Private ReadOnly connectionString As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"

    Public Sub PhatAmThanh()
        Try
            Dim trangThai As String = ""

            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT ThongTinData FROM ThongTin WHERE ID = 6", conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        trangThai = result.ToString().Trim().ToUpper()
                    End If
                End Using
            End Using

            ' Kiểm tra và phát âm thanh nếu đang bật
            If trangThai = "TRUE" Then
                Console.Beep(1100, 150)
            End If

        Catch ex As Exception
            ' Không thông báo lỗi để tránh làm phiền, nhưng có thể ghi log nếu cần
            ' MessageBox.Show("Lỗi khi kiểm tra trạng thái âm thanh: " & ex.Message)
        End Try
    End Sub
End Module
