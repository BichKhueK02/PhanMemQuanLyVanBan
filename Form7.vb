Imports System.Threading.Tasks
Imports System.Data.SQLite

Public Class Form7
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private originalFormSize As Size
    Private originalControls As New Dictionary(Of Control, Rectangle) ' Khai báo Dictionary
    Private formLoaded As Boolean = False
    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                                (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = True
        originalFormSize = Me.Size
        Me.AcceptButton = Btn_dong
    End Sub
    Private Sub Form8_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If formLoaded Then Exit Sub
        formLoaded = True

        With Text_nguoiviet
            .Focus()
            .SelectionStart = 0
            .SelectionLength = 0
        End With
    End Sub
    Private Sub Form8_Deactivate(sender As Object, e As EventArgs) Handles Me.Deactivate
        Me.Close()
    End Sub

    Private Sub Btn_dong_Click_1(sender As Object, e As EventArgs) Handles Btn_dong.Click
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Xèm thông tin Admin", "Đã xem!")
        Close()
    End Sub

End Class
