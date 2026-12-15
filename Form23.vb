Imports System.Data.SQLite

Public Class Form23
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"

    Private Sub Form23_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.CenterToScreen()
        Me.AcceptButton = KryptonButton1_Them
        KichHoatESC(Me) ' Nếu bạn có hàm ESC đóng Form
        LoadKyHieu() ' Load dữ liệu khi mở Form
        KryptonTextBox2_ID.ReadOnly = True
    End Sub

    Private Sub LoadKyHieu()
        RemoveHandler DgvKyHieu.SelectionChanged, AddressOf DgvKyHieu_SelectionChanged

        Using conn As New SQLiteConnection(connectionString4)
            conn.Open()
            Dim da As New SQLiteDataAdapter("SELECT * FROM DanhSachKyHieu ORDER BY ID", conn)
            Dim dt As New DataTable
            da.Fill(dt)

            ' Giải mã TenKyHieu trước khi gán DataSource
            For Each row As DataRow In dt.Rows
                row("TenKyHieu") = GiaiMa(row("TenKyHieu").ToString())
            Next

            DgvKyHieu.DataSource = dt
        End Using

        DgvKyHieu.Columns("ID").HeaderText = "Mã ID"
        DgvKyHieu.Columns("TenKyHieu").HeaderText = "Tên Ký Hiệu"
        DgvKyHieu.Columns("GhiChu").HeaderText = "Ghi Chú"
        DgvKyHieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        AddHandler DgvKyHieu.SelectionChanged, AddressOf DgvKyHieu_SelectionChanged

        ' Chọn dòng đầu tiên hợp lệ để hiển thị ID
        If DgvKyHieu.Rows.Count > 0 Then
            For Each r As DataGridViewRow In DgvKyHieu.Rows
                If Not r.IsNewRow Then
                    DgvKyHieu.CurrentCell = r.Cells("ID") ' hoặc Cells(0)
                    Exit For
                End If
            Next
        End If
    End Sub


    Private Sub DgvKyHieu_SelectionChanged(sender As Object, e As EventArgs) Handles DgvKyHieu.SelectionChanged
        If DgvKyHieu.CurrentRow IsNot Nothing AndAlso DgvKyHieu.CurrentRow.Cells.Count > 0 Then
            KryptonTextBox2_ID.Text = DgvKyHieu.CurrentRow.Cells(0).Value.ToString()  ' ID
            TxtTenKyHieu.Text = DgvKyHieu.CurrentRow.Cells("TenKyHieu").Value.ToString()  ' đã giải mã
            Com_GhiChu.Text = DgvKyHieu.CurrentRow.Cells("GhiChu").Value.ToString()
        End If
    End Sub


    Private Sub KryptonButton1_Them_Click(sender As Object, e As EventArgs) Handles KryptonButton1_Them.Click
        Dim ten As String = TxtTenKyHieu.Text.Trim()
        Dim ghiChu As String = Com_GhiChu.Text.Trim()

        ' Kiểm tra rỗng cả 2 trường
        If String.IsNullOrEmpty(ten) Then
            MessageBox.Show("Tên ký hiệu không được để trống.")
            TxtTenKyHieu.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(ghiChu) Then
            MessageBox.Show("Ghi chú không được để trống.")
            Com_GhiChu.Focus()
            Exit Sub
        End If

        ' Mã hóa TenKyHieu trước khi lưu
        Dim ten_mahoa As String = MaHoa(ten)

        Using conn As New SQLiteConnection(connectionString4)
            conn.Open()
            Dim cmd As New SQLiteCommand("INSERT INTO DanhSachKyHieu (TenKyHieu, GhiChu) VALUES (@ten, @ghichu)", conn)
            cmd.Parameters.AddWithValue("@ten", ten_mahoa)
            cmd.Parameters.AddWithValue("@ghichu", ghiChu)
            cmd.ExecuteNonQuery()
        End Using

        LoadKyHieu()
        TxtTenKyHieu.Clear()
        Com_GhiChu.SelectedIndex = -1
    End Sub

    Private Sub KryptonButton2_Sua_Click(sender As Object, e As EventArgs) Handles KryptonButton2_Sua.Click
        If DgvKyHieu.CurrentRow Is Nothing Then Exit Sub

        Dim id As Integer = CInt(DgvKyHieu.CurrentRow.Cells("ID").Value)
        Dim ten As String = TxtTenKyHieu.Text.Trim()
        Dim ghiChu As String = Com_GhiChu.Text.Trim()

        ' Kiểm tra rỗng cả 2 trường
        If String.IsNullOrEmpty(ten) Then
            MessageBox.Show("Tên ký hiệu không được để trống.")
            TxtTenKyHieu.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(ghiChu) Then
            MessageBox.Show("Ghi chú không được để trống.")
            Com_GhiChu.Focus()
            Exit Sub
        End If

        ' Mã hóa TenKyHieu trước khi lưu
        Dim ten_mahoa As String = MaHoa(ten)

        Using conn As New SQLiteConnection(connectionString4)
            conn.Open()
            Dim cmd As New SQLiteCommand("UPDATE DanhSachKyHieu SET TenKyHieu = @ten, GhiChu = @ghichu WHERE ID = @id", conn)
            cmd.Parameters.AddWithValue("@ten", ten_mahoa)
            cmd.Parameters.AddWithValue("@ghichu", ghiChu)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        End Using

        LoadKyHieu()
    End Sub


    ' Xóa ký hiệu đã chọn
    Private Sub KryptonButton3_Xoa_Click(sender As Object, e As EventArgs) Handles KryptonButton3_Xoa.Click
        If DgvKyHieu.CurrentRow Is Nothing Then Exit Sub
        Dim id As Integer = CInt(DgvKyHieu.CurrentRow.Cells("ID").Value)
        If MessageBox.Show("Bạn có chắc muốn xóa ký hiệu này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Using conn As New SQLiteConnection(connectionString4)
                conn.Open()
                Dim cmd As New SQLiteCommand("DELETE FROM DanhSachKyHieu WHERE ID = @id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
            LoadKyHieu()
        End If
    End Sub


End Class
