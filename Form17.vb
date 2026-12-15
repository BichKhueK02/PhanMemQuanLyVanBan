
Imports System.Data.SQLite
Imports System.IO
Public Class Form17
    Private ReadOnly connectionString3 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL3 & ";Version=3;"
    Private currentID As Integer = -1
    Private recordID As Integer

    ' Constructor nhận ID từ Form21
    Public Sub New(id As Integer)
        InitializeComponent()
        recordID = id
    End Sub
    Private Sub Form17_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sw = Screen.PrimaryScreen.WorkingArea.Width
        Dim sh = Screen.PrimaryScreen.WorkingArea.Height
        With Me
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            .Location = New Point((sw - .Width) \ 2, (sh - .Height) \ 2)
        End With
        If recordID > 0 Then
            LoadRecordByID(recordID)   ' <-- đổi tên đúng với hàm bạn đã viết
        End If
    End Sub
    Private Sub LoadRecordByID(id As Integer)
        Try
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()
                Dim sql As String = "SELECT * FROM CongVanDi WHERE ID = @id"
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Lưu ID hiện tại
                            currentID = id

                            ' Điền dữ liệu vào các control, dùng GiaiMa
                            KryptonTextBox2_SoVanBan.Text = GiaiMa(reader("SoVaKyHieuVanBan").ToString())
                            KryptonTextBox1_NgayThangNamCuaVanBan.Text = GiaiMa(reader("NgayThangVanBan").ToString())
                            RichTextBox1_TheLoaiVanBan_TrichYeuNoiDung.Text = GiaiMa(reader("TheLoaiVanBan_TrichYeuNoiDung").ToString())
                            KryptonTextBox1_NguoiKy.Text = GiaiMa(reader("NguoiKy").ToString())
                            KryptonTextBox3_NoiNhanVanBan.Text = GiaiMa(reader("NoiNhanVanBan").ToString())
                            KryptonTextBox4_DonViChuTriSoanThao.Text = GiaiMa(reader("DonViChuTriSoanThao").ToString())
                            KryptonTextBox5_SoBanDongDau.Text = GiaiMa(reader("SoBanDongDau").ToString())
                            KryptonTextBox6_NgayChuyen.Text = GiaiMa(reader("NgayChuyen").ToString())
                            KryptonTextBox1_GhiChu.Text = GiaiMa(reader("GhiChu").ToString())
                        Else
                            MessageBox.Show($"Không tìm thấy công văn với ID = {id}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            currentID = -1
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load công văn: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub KryptonButton1_CapNhatThongTin_Click(sender As Object, e As EventArgs) Handles KryptonButton1_CapNhatThongTin.Click
        ' Dùng biến toàn cục currentID đã lưu khi LoadRecordByID
        If currentID <= 0 Then
            MessageBox.Show("ID bản ghi không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()
                Dim sql As String = "UPDATE CongVanDi SET 
                            SoVaKyHieuVanBan = @SoVaKyHieuVanBan,
                            NgayThangVanBan = @NgayThangVanBan,
                            TheLoaiVanBan_TrichYeuNoiDung = @TheLoaiVanBan_TrichYeuNoiDung,
                            NguoiKy = @NguoiKy,
                            NoiNhanVanBan = @NoiNhanVanBan,
                            DonViChuTriSoanThao = @DonViChuTriSoanThao,
                            SoBanDongDau = @SoBanDongDau,
                            NgayChuyen = @NgayChuyen,
                            GhiChu = @GhiChu
                          WHERE ID = @ID"

                Using cmd As New SQLiteCommand(sql, conn)
                    ' Gán tham số từ các control, dùng MaHoa trước khi lưu
                    cmd.Parameters.AddWithValue("@SoVaKyHieuVanBan", MaHoa(KryptonTextBox2_SoVanBan.Text.Trim()))
                    cmd.Parameters.AddWithValue("@NgayThangVanBan", MaHoa(KryptonTextBox1_NgayThangNamCuaVanBan.Text.Trim()))
                    cmd.Parameters.AddWithValue("@TheLoaiVanBan_TrichYeuNoiDung", MaHoa(RichTextBox1_TheLoaiVanBan_TrichYeuNoiDung.Text.Trim()))
                    cmd.Parameters.AddWithValue("@NguoiKy", MaHoa(KryptonTextBox1_NguoiKy.Text.Trim()))
                    cmd.Parameters.AddWithValue("@NoiNhanVanBan", MaHoa(KryptonTextBox3_NoiNhanVanBan.Text.Trim()))
                    cmd.Parameters.AddWithValue("@DonViChuTriSoanThao", MaHoa(KryptonTextBox4_DonViChuTriSoanThao.Text.Trim()))
                    cmd.Parameters.AddWithValue("@SoBanDongDau", MaHoa(KryptonTextBox5_SoBanDongDau.Text.Trim()))
                    cmd.Parameters.AddWithValue("@NgayChuyen", MaHoa(KryptonTextBox6_NgayChuyen.Text.Trim()))
                    cmd.Parameters.AddWithValue("@GhiChu", MaHoa(KryptonTextBox1_GhiChu.Text.Trim()))
                    cmd.Parameters.AddWithValue("@ID", currentID)

                    Dim rowsAffected = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        Me.Close()
                    Else
                        MessageBox.Show("Không tìm thấy bản ghi để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class