Imports System.IO
Imports System.Threading.Tasks
Imports ClosedXML.Excel
Imports System.Data.SQLite
Imports System.Text
Imports System.Security.Cryptography
Public Class Form11
    Public Event KhoiPhucDuLieu(filePath As String)
    Private Sub Form14_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.KeyPreview = True
        KichHoatESC(Me)
    End Sub
    Private Sub ListView1_ItemCheck(sender As Object, e As ItemCheckEventArgs)
        If e.NewValue = CheckState.Checked Then
            For i As Integer = 0 To ListView1.Items.Count - 1
                If i <> e.Index Then ListView1.Items(i).Checked = False
            Next
        End If
    End Sub
    ' --- Resize cột ---
    Private Sub ResizeListViewColumns(sender As Object, e As EventArgs)
        If ListView1.Columns.Count <> 4 Then Return
        Dim totalWidth As Integer = ListView1.ClientSize.Width - SystemInformation.VerticalScrollBarWidth
        With ListView1.Columns
            .Item(0).Width = CInt(totalWidth * 0.6)   ' tên tệp dài hơn
            .Item(1).Width = CInt(totalWidth * 0.15)  ' ngày tạo
            .Item(2).Width = CInt(totalWidth * 0.12)  ' dung lượng
            .Item(3).Width = CInt(totalWidth * 0.13)  ' thể loại
        End With
    End Sub
    ' --- Tắt hoàn toàn highlight và xử lý click vào item ---



    Private Sub Form14_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Đặt form ở giữa màn hình
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                                (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)

    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim message =
        "📂 Thư mục Dữ liệu người dùng an toàn:" & vbCrLf & vbCrLf &
        "- Chứa các tệp dữ liệu do người dùng tạo ra và được bảo vệ an toàn." & vbCrLf &
        "- Không bị mất khi gỡ cài đặt hoặc cập nhật phần mềm." & vbCrLf &
        "- Chỉ tồn tại trên máy tính này." & vbCrLf &
        "- Dữ liệu đã được mã hóa (AES-256 / CBC / PKCS7, IV ngẫu nhiên mỗi lần, key 256-bit)." & vbCrLf &
        "- Lưu ý: Dữ liệu cũ có thể không giải mã được nếu thuật toán hoặc chương trình sinh khóa thay đổi." & vbCrLf & vbCrLf &
        "🔒 Vui lòng sao lưu dữ liệu trước khi gỡ cài đặt hoặc cập nhật phần mềm."

        MessageBox.Show(message, "Giới thiệu thư mục ẩn", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub TrangChu_Click(sender As Object, e As EventArgs) Handles TrangChu.Click
        Me.Close()
    End Sub

End Class
