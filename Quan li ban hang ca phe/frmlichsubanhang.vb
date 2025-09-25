Public Class frmlichsubanhang
    Dim bs As New BindingSource()
    Private Sub frmlichsubanhang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLichSu()
        dgvlichsubanhang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvlichsubanhang.AllowUserToAddRows = False
        dgvlichsubanhang.CellBorderStyle = DataGridViewCellBorderStyle.None
        LoadLichSu()
    End Sub

    Private Sub LoadLichSu(Optional ByVal sodt As String = "")
        Dim query As String = "SELECT MaHD, TenKhachHang, SoDT, NgayLap, TongTien FROM HoaDon"
        If sodt.Trim() <> "" Then
            query &= " WHERE SoDT LIKE '%" & sodt.Trim() & "%'"
        End If
        Thuvien.ThucThiSQL(sql)
        Thuvien.GanDL(dgvlichsubanhang, "SELECT * FROM HoaDon")
    End Sub


    Private Sub LoadLichSu()
        Dim dt As DataTable = Thuvien.laydl("SELECT * FROM HoaDon")
        bs.DataSource = dt
        dgvlichsubanhang.DataSource = bs
    End Sub

    Private Sub TimKiemLichSu()
        Dim keyword As String = txtsearch2.Text.Trim().Replace("'", "''")

        If keyword = "" Then
            bs.RemoveFilter()
        Else
            bs.Filter = $"TenKhachHang LIKE '%{keyword}%'"
        End If
    End Sub
    Private Sub Pic_Search2_Click(sender As Object, e As EventArgs) Handles Pic_Search2.Click
        TimKiemLichSu()
    End Sub

    ' Khi nhấn Enter trong ô tìm kiếm
    Private Sub txtsearch2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsearch2.KeyDown
        If e.KeyCode = Keys.Enter Then
            TimKiemLichSu()
        End If
    End Sub

    ' Khi xóa hết chữ thì reset lại dữ liệu
    Private Sub txtsearch2_TextChanged(sender As Object, e As EventArgs) Handles txtsearch2.TextChanged
        If txtsearch2.Text.Trim() = "" Then
            TimKiemLichSu()
        End If
    End Sub

End Class