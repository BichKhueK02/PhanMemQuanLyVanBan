Imports System.Data.SQLite
Imports System.IO

Public Class Form19
    Private SoIDMaMeoCamCanSua As Integer = -1
    Private ReadOnly connectionString2 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL2 & ";Version=3;"
    Private Sub Form24_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            '.MinimumSize = New Size(800, 600)
            ' --- canh giữa màn hình ---
            Dim sw = Screen.PrimaryScreen.WorkingArea.Width
            Dim sh = Screen.PrimaryScreen.WorkingArea.Height
            .Location = New Point((sw - .Width) \ 2, (sh - .Height) \ 2)
        End With
    End Sub
    Private Sub Form24_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'Try
        KichHoatESC(Me)
        Me.KeyPreview = True
        Me.AcceptButton = KryptonButton1_CapNhatThongTin
    End Sub
    ' --- Constructor nhận ID từ Form4 ---
    Public Sub New(id As Integer)
        InitializeComponent()   ' BẮT BUỘC phải gọi trước khi truy cập control
        SoIDMaMeoCamCanSua = id
    End Sub
    ' Nếu bạn vẫn muốn giữ constructor mặc định (không truyền id), có thể thêm overload:
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Form19_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            Dim sw = Screen.PrimaryScreen.WorkingArea.Width
            Dim sh = Screen.PrimaryScreen.WorkingArea.Height
            .Location = New Point((sw - .Width) \ 2, (sh - .Height) \ 2)
        End With
        Me.KeyPreview = True
        Me.AcceptButton = KryptonButton1_CapNhatThongTin
    End Sub

    Private Sub Form19_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        KichHoatESC(Me)
        ' Nếu có ID hợp lệ, load dữ liệu sang controls
        If SoIDMaMeoCamCanSua > 0 Then
            LoadRecordById(SoIDMaMeoCamCanSua)
        End If
    End Sub
    ' --- Hàm chung để set text cho control bằng tên (tìm đệ quy) ---
    Private Sub SetControlText(controlName As String, value As String)
        If String.IsNullOrEmpty(controlName) Then Return
        Try
            Dim ctrls() As Control = Me.Controls.Find(controlName, True)
            If ctrls IsNot Nothing AndAlso ctrls.Length > 0 Then
                Dim ctrl As Control = ctrls(0)
                Dim prop = ctrl.GetType().GetProperty("Text")
                If prop IsNot Nothing AndAlso prop.CanWrite Then
                    prop.SetValue(ctrl, If(value, ""), Nothing)
                End If
            End If
        Catch
            ' ignore
        End Try
    End Sub
    Dim mapping As New Dictionary(Of String, String) From {
    {"KryptonTextBox1_SoDen", "SoDen"},
    {"KryptonTextBox1_SoKyHieuVanBan", "SoVaKyHieuVanBan"}, ' Sửa: dùng SoVaKyHieuVanBan
    {"Com_NgayThangNamCuaVanBan", "NgayThangVanBan"},
    {"Com_NgayThangNamDen", "NgayDen"},
    {"Com_NgayThangNamNhanVanBan", "NgayNhan"},
    {"Com_NoiGuiVanBan", "NoiGuiVanBan"},
    {"Com_TheLoai", "TheLoaiVanBan"},
    {"RichTextBox1_VeViec", "TrichYeuNoiDung"},
    {"Com_NoiNhanHoacNguoiNhan", "DonViNhanHoacNguoiNhan"},
    {"KryptonTextBox1_YKienCuaLanhDao", "YKienChiDaoCuaLanhDao"},
    {"KryptonTextBox1_GhiChu", "GhiChu"}
}
    '=== Thêm đoạn này vào đầu Form19 ===
    ' Map giữa tên control trong code và tên thật trong Form Designer
    Private controlMap As New Dictionary(Of String, String) From {
    {"Com_NgayDen", "ComboBox_NgayDen"},
    {"Com_ThangDen", "ComboBox_ThangDen"},
    {"Com_NamDen", "ComboBox_NamDen"},
    {"Com_NgayCuaVanBan", "ComboBox_NgayCuaVanBan"},
    {"Com_ThangCuaVanBan", "ComboBox_ThangCuaVanBan"},
    {"Com_NamCuaVanBan", "ComboBox_NamCuaVanBan"},
    {"Com_NgayNhan", "ComboBox_NgayNhan"},
    {"Com_ThangNhan", "ComboBox_ThangNhan"},
    {"Com_NamNhan", "ComboBox_NamNhan"}
}

    Private Sub LoadRecordById(id As Integer)
        Try
            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()
                Dim sql As String = "SELECT * FROM CongVanDen WHERE ID=@ID"

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@ID", id)

                    Using rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            For Each kvp In mapping
                                Dim ctrlName As String = kvp.Key
                                Dim columnName As String = kvp.Value

                                Dim value As String = ""
                                If rdr(columnName) IsNot DBNull.Value Then
                                    value = GiaiMa(rdr(columnName).ToString())
                                End If

                                ' Tìm control trên Form trước khi gán
                                Dim ctrls() As Control = Me.Controls.Find(ctrlName, True)
                                If ctrls IsNot Nothing AndAlso ctrls.Length > 0 Then
                                    Dim ctrl As Control = ctrls(0)
                                    Dim prop = ctrl.GetType().GetProperty("Text")
                                    If prop IsNot Nothing AndAlso prop.CanWrite Then
                                        prop.SetValue(ctrl, value, Nothing)
                                    End If
                                End If
                            Next
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi load dữ liệu để sửa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub KryptonButton1_CapNhatThongTin_Click(sender As Object, e As EventArgs) Handles KryptonButton1_CapNhatThongTin.Click
        Try
            If SoIDMaMeoCamCanSua <= 0 Then
                MessageBox.Show("❌ ID bản ghi không hợp lệ, không thể cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()

                ' === KIỂM TRA DỮ LIỆU BẮT BUỘC ===
                Dim danhSachKiemTra As (Control, String)() = {
                (Com_NgayThangNamDen, "Ngày đến"),
                (KryptonTextBox1_SoDen, "Số đến"),
                (KryptonTextBox1_SoKyHieuVanBan, "Số/Ký hiệu văn bản"),
                (Com_NgayThangNamCuaVanBan, "Ngày của văn bản"),
                (Com_NoiGuiVanBan, "Nơi gửi văn bản"),
                (Com_TheLoai, "Thể loại văn bản"),
                (RichTextBox1_VeViec, "Trích yếu nội dung"),
                (Com_NoiNhanHoacNguoiNhan, "Nơi nhận/Người nhận")
            }

                For Each item In danhSachKiemTra
                    If String.IsNullOrWhiteSpace(item.Item1.Text) Then
                        MessageBox.Show($"⚠️ Vui lòng nhập thông tin: {item.Item2}", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        item.Item1.Focus()
                        Exit Sub
                    End If
                Next

                ' === LẤY DỮ LIỆU VÀ MÃ HÓA ===
                Dim ngayDen As Object = If(String.IsNullOrWhiteSpace(Com_NgayThangNamDen.Text), DBNull.Value, MaHoa(Com_NgayThangNamDen.Text.Trim()))
                Dim soDen As Object = If(String.IsNullOrWhiteSpace(KryptonTextBox1_SoDen.Text), DBNull.Value, MaHoa(KryptonTextBox1_SoDen.Text.Trim()))
                Dim soKyHieu As Object = If(String.IsNullOrWhiteSpace(KryptonTextBox1_SoKyHieuVanBan.Text), DBNull.Value, MaHoa(KryptonTextBox1_SoKyHieuVanBan.Text.Trim()))
                Dim ngayVB As Object = If(String.IsNullOrWhiteSpace(Com_NgayThangNamCuaVanBan.Text), DBNull.Value, MaHoa(Com_NgayThangNamCuaVanBan.Text.Trim()))
                Dim noiGui As Object = If(String.IsNullOrWhiteSpace(Com_NoiGuiVanBan.Text), DBNull.Value, MaHoa(Com_NoiGuiVanBan.Text.Trim()))
                Dim theLoai As Object = If(String.IsNullOrWhiteSpace(Com_TheLoai.Text), DBNull.Value, MaHoa(Com_TheLoai.Text.Trim()))
                Dim trichYeu As Object = If(String.IsNullOrWhiteSpace(RichTextBox1_VeViec.Text), DBNull.Value, MaHoa(RichTextBox1_VeViec.Text.Trim()))
                Dim yKien As Object = If(String.IsNullOrWhiteSpace(KryptonTextBox1_YKienCuaLanhDao.Text), DBNull.Value, MaHoa(KryptonTextBox1_YKienCuaLanhDao.Text.Trim()))
                Dim donViNhan As Object = If(String.IsNullOrWhiteSpace(Com_NoiNhanHoacNguoiNhan.Text), DBNull.Value, MaHoa(Com_NoiNhanHoacNguoiNhan.Text.Trim()))
                Dim ngayNhan As Object = If(String.IsNullOrWhiteSpace(Com_NgayThangNamNhanVanBan.Text), DBNull.Value, MaHoa(Com_NgayThangNamNhanVanBan.Text.Trim()))
                Dim ghiChu As Object = If(String.IsNullOrWhiteSpace(KryptonTextBox1_GhiChu.Text), DBNull.Value, MaHoa(KryptonTextBox1_GhiChu.Text.Trim()))

                ' === CÂU LỆNH UPDATE ===
                Dim sql As String = "
                UPDATE CongVanDen SET
                    NgayDen=@NgayDen,
                    SoDen=@SoDen,
                    SoVaKyHieuVanBan=@SoKyHieu,
                    NgayThangVanBan=@NgayThangVanBan,
                    NoiGuiVanBan=@NoiGui,
                    TheLoaiVanBan=@TheLoai,
                    TrichYeuNoiDung=@TrichYeu,
                    YKienChiDaoCuaLanhDao=@YKien,
                    DonViNhanHoacNguoiNhan=@DonViNhan,
                    NgayNhan=@NgayNhan,
                    GhiChu=@GhiChu
                WHERE ID=@ID
            "

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@NgayDen", ngayDen)
                    cmd.Parameters.AddWithValue("@SoDen", soDen)
                    cmd.Parameters.AddWithValue("@SoKyHieu", soKyHieu)
                    cmd.Parameters.AddWithValue("@NgayThangVanBan", ngayVB)
                    cmd.Parameters.AddWithValue("@NoiGui", noiGui)
                    cmd.Parameters.AddWithValue("@TheLoai", theLoai)
                    cmd.Parameters.AddWithValue("@TrichYeu", trichYeu)
                    cmd.Parameters.AddWithValue("@YKien", yKien)
                    cmd.Parameters.AddWithValue("@DonViNhan", donViNhan)
                    cmd.Parameters.AddWithValue("@NgayNhan", ngayNhan)
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu)
                    cmd.Parameters.AddWithValue("@ID", SoIDMaMeoCamCanSua)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            'Label20_Thongbao.Text = "Cập nhật thành công!"
            'LamMoiLabel(Label20_Thongbao, 800)
            ' --- Reload Form4 nếu đang mở ---
            Dim frm4 = Application.OpenForms.OfType(Of Form4)().FirstOrDefault()
            If frm4 IsNot Nothing Then
                frm4.LoadData()
            End If

            Me.DialogResult = DialogResult.OK
            Me.Close()
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Chỉnh sửa thông tin công văn", "Thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi cập nhật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    '=== Sửa lại hoàn chỉnh hàm GetControlTextSafe ===
    Private Function GetControlTextSafe(controlName As String) As String
        Try
            ' Nếu control có tên khác trong Form Designer → dùng mapping để truy ngược tên thật
            If controlMap.ContainsKey(controlName) Then
                controlName = controlMap(controlName)
            End If
            ' Tìm control theo tên
            Dim ctrls() As Control = Me.Controls.Find(controlName, True)
            If ctrls IsNot Nothing AndAlso ctrls.Length > 0 Then
                Dim ctrl As Control = ctrls(0)
                Dim prop = ctrl.GetType().GetProperty("Text")
                If prop IsNot Nothing Then
                    Dim val = prop.GetValue(ctrl, Nothing)
                    If val IsNot Nothing Then
                        Return val.ToString().Trim()
                    End If
                End If
            End If
            ' Nếu không tìm thấy, trả về chuỗi rỗng
            Return String.Empty
        Catch ex As Exception
            ' Không cho form bị lỗi, chỉ trả rỗng
            Return String.Empty
        End Try
    End Function
End Class

