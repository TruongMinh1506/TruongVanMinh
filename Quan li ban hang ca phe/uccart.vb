Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class uccart
    Private tienKhachTra As Integer
    Private tienThua As Integer
    Dim dt As DataTable = laydl("SELECT * FROM DoUong")
    Public Sub ThemMon(MaMon As String, TenMon As String, Gia As Integer, soLuong As Integer)
        Dim found As Boolean = False

        ' Kiểm tra món đã có chưa
        For Each row As DataGridViewRow In dgvgiohang.Rows
            If row.Cells("MaMon").Value = MaMon Then
                row.Cells("SoLuong").Value += soLuong
                row.Cells("ThanhTien").Value = row.Cells("SoLuong").Value * Gia
                TinhTongTien()
                Exit Sub
            End If
        Next

        ' Thêm mới nếu chưa có
        dgvgiohang.Rows.Add(MaMon, TenMon, Gia, soLuong, Gia * soLuong)
        TinhTongTien()
    End Sub

    Private Sub TinhTongTien()
        Dim tong As Integer = 0
        For Each row As DataGridViewRow In dgvgiohang.Rows
            tong += CInt(row.Cells("ThanhTien").Value)
        Next
        lbltongtien.Text = tong.ToString("N0") & " VNĐ"
    End Sub
    Private Sub uccart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With dgvgiohang.Columns
            .Add("MaMon", "Mã Món")
            .Add("TenMon", "Tên Món")
            .Add("Gia", "Giá")
            .Add("SoLuong", "Số lượng")
            .Add("ThanhTien", "Thành tiền")
        End With
    End Sub

    Private Sub btnxoagiohang_Click(sender As Object, e As EventArgs) Handles btnxoagiohang.Click
        If MessageBox.Show("Bạn có chắc muốn xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            dgvgiohang.Rows.Clear()
            lbltongtien.Text = "0 VNĐ"
        End If
    End Sub

    Private Sub btnthanhtoan_Click(sender As Object, e As EventArgs) Handles btnthanhtoan.Click
        Dim conn As SqlConnection = ketnoi()
        conn.Open()

        ' Lấy tổng tiền từ label
        Dim tongTienText As String = lbltongtien.Text.Replace(" VNĐ", "").Replace(",", "").Trim()
        Dim tongTien As Integer
        If Not Integer.TryParse(tongTienText, tongTien) Then
            MessageBox.Show("Giá trị Tổng tiền không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
            Exit Sub
        End If

        ' Kiểm tra tiền khách đưa
        Dim tienKhachTraText As String = txtpayment.Text.Replace(",", "").Trim()
        If Not Integer.TryParse(tienKhachTraText, tienKhachTra) Then
            MessageBox.Show("Vui lòng nhập số tiền khách đưa hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            conn.Close()
            Exit Sub
        End If

        If tienKhachTra < tongTien Then
            MessageBox.Show("Tiền khách đưa không đủ để thanh toán!", "Thiếu tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            conn.Close()
            Exit Sub
        End If

        tienThua = tienKhachTra - tongTien

        ' Thêm hóa đơn
        Dim maHD As Integer
        Using cmdHD As New SqlCommand("
        INSERT INTO HoaDon (TenKhachHang, SoDT, NgayLap, TongTien)
        VALUES (@ten, @sdt, @ngay, @tong);
        SELECT SCOPE_IDENTITY();", conn)

            cmdHD.Parameters.AddWithValue("@ten", txttenkhachhang.Text)
            cmdHD.Parameters.AddWithValue("@sdt", txtsodt.Text)
            cmdHD.Parameters.AddWithValue("@ngay", DateTime.Now)
            cmdHD.Parameters.AddWithValue("@tong", tongTien)

            maHD = Convert.ToInt32(cmdHD.ExecuteScalar())
        End Using

        ' Thêm chi tiết hóa đơn
        For Each row As DataGridViewRow In dgvgiohang.Rows
            If row.IsNewRow Then Continue For
            Using cmdCT As New SqlCommand("
            INSERT INTO ChiTietHoaDon (MaHD, MaDoUong, SoLuong)
            VALUES (@mahd, @madu, @soluong)", conn)

                cmdCT.Parameters.AddWithValue("@mahd", maHD)
                cmdCT.Parameters.AddWithValue("@madu", row.Cells("MaMon").Value.ToString())
                cmdCT.Parameters.AddWithValue("@soluong", Convert.ToInt32(row.Cells("SoLuong").Value))
                cmdCT.ExecuteNonQuery()
            End Using
        Next

        conn.Close()

        ' In hóa đơn
        PrintDocument1.DefaultPageSettings.PaperSize = New Printing.PaperSize("Bill", 280, 500)
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()

        ' Reset giao diện
        MessageBox.Show("Thanh toán thành công!")
        dgvgiohang.Rows.Clear()
        lbltongtien.Text = "0 VNĐ"
        txtpayment.Clear()
        txttenkhachhang.Clear()
        txtsodt.Clear()
    End Sub

    ' ==================== IN HÓA ĐƠN ====================
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        Dim fontHeader As New Font("Arial", 14, FontStyle.Bold)
        Dim fontSub As New Font("Arial", 10, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim y As Integer = 30

        ' Tiêu đề
        Dim title As String = "HÓA ĐƠN BÁN HÀNG"
        Dim titleSize As SizeF = g.MeasureString(title, fontHeader)
        Dim centerX As Single = (e.PageBounds.Width - titleSize.Width) / 2
        g.DrawString(title, fontHeader, Brushes.Black, centerX, y)
        y += 40

        ' Thông tin khách hàng
        g.DrawString("Tên KH: " & txttenkhachhang.Text, fontSub, Brushes.Black, 10, y) : y += 20
        g.DrawString("SĐT: " & txtsodt.Text, fontSub, Brushes.Black, 10, y) : y += 20
        g.DrawString("Ngày: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontSub, Brushes.Black, 10, y) : y += 30

        ' Tiêu đề bảng món
        g.DrawString("Tên món", fontBold, Brushes.Black, 10, y)
        g.DrawString("SL", fontBold, Brushes.Black, 180, y)
        g.DrawString("Giá", fontBold, Brushes.Black, 230, y)
        y += 20

        ' Dữ liệu món
        For Each row As DataGridViewRow In dgvgiohang.Rows
            If row.IsNewRow Then Continue For
            Dim tenMon As String = row.Cells("TenMon").Value.ToString()
            Dim soLuong As Integer = Convert.ToInt32(row.Cells("SoLuong").Value)
            Dim gia As Integer = Convert.ToInt32(row.Cells("Gia").Value)

            g.DrawString(tenMon, fontSub, Brushes.Black, 10, y)
            g.DrawString(soLuong.ToString(), fontSub, Brushes.Black, 180, y)
            g.DrawString(String.Format("{0:N0}", gia), fontSub, Brushes.Black, 230, y)
            y += 20
        Next

        ' Tổng tiền
        y += 10
        g.DrawString("Tổng tiền: " & lbltongtien.Text, fontBold, Brushes.Black, 10, y) : y += 20

        ' Tiền khách đưa + Tiền thừa
        g.DrawString("Tiền khách đưa: " & String.Format("{0:N0} VNĐ", tienKhachTra), fontSub, Brushes.Black, 10, y) : y += 20
        g.DrawString("Tiền thừa: " & String.Format("{0:N0} VNĐ", tienThua), fontBold, Brushes.Black, 10, y)
    End Sub
End Class
