Public Class frmnguyenlieu
    Private Sub frmnguyenlieu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "Select * from nguyenlieucaphe"
        dgvnguyenlieu.DataSource = laydl(sql)
        dgvnguyenlieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvnguyenlieu.AllowUserToAddRows = False

        Thuvien.GanDL(dgvnguyenlieu, "SELECT * FROM NguyenLieuCaPhe")
        ThemNutXoa()
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Dim frm As New frmthemnguyenlieu()
        frm.ShowDialog()

        Thuvien.GanDL(dgvnguyenlieu, "SELECT * FROM NguyenLieuCaPhe")
    End Sub

    Private Sub ThemNutXoa()
        If dgvnguyenlieu.Columns.Contains("btnXoa") = False Then
            Dim btnXoa As New DataGridViewButtonColumn()
            btnXoa.Name = "btnXoa"
            btnXoa.HeaderText = ""
            btnXoa.Text = ""
            btnXoa.Width = 40
            btnXoa.UseColumnTextForButtonValue = False
            btnXoa.DefaultCellStyle.BackColor = Color.Red
            btnXoa.DefaultCellStyle.ForeColor = Color.White
            btnXoa.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            btnXoa.FlatStyle = FlatStyle.Flat 
            dgvnguyenlieu.Columns.Add(btnXoa)
            dgvnguyenlieu.Columns("btnXoa").Width = 30
        End If
    End Sub
    Private Sub dgvnguyenlieu_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvnguyenlieu.CellPainting
        If e.ColumnIndex = dgvnguyenlieu.Columns("btnXoa").Index AndAlso e.RowIndex >= 0 Then
            ' Ngăn vẽ viền ô
            e.AdvancedBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None

            ' Xoá nền ô (không dùng PaintBackground nữa)
            e.Graphics.FillRectangle(Brushes.Brown, e.CellBounds) ' Cho nền khớp màu form nếu cần

            ' Vẽ hình tròn
            Dim g As Graphics = e.Graphics
            Dim diameter As Integer = 18
            Dim x As Integer = e.CellBounds.X + (e.CellBounds.Width - diameter) \ 2
            Dim y As Integer = e.CellBounds.Y + (e.CellBounds.Height - diameter) \ 2
            Dim circleRect As New Rectangle(x, y, diameter, diameter)

            Using brush As New SolidBrush(Color.Red)
                g.FillEllipse(brush, circleRect)
            End Using

            ' Vẽ dấu "X" trắng ở giữa
            Using font As New Font("Arial", 10, FontStyle.Bold),
              brushText As New SolidBrush(Color.White),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("X", font, brushText, circleRect, sf)
            End Using

            e.Handled = True
        End If
    End Sub
    Private Sub dgvnguyenlieu_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvnguyenlieu.CellContentClick
        If e.ColumnIndex = dgvnguyenlieu.Columns("btnXoa").Index AndAlso e.RowIndex >= 0 Then
            Dim id As Integer = Convert.ToInt32(dgvnguyenlieu.Rows(e.RowIndex).Cells("ID").Value)

            If MessageBox.Show("Bạn có chắc muốn xoá nguyên liệu này?", "Xác nhận",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim sql As String = "DELETE FROM NguyenLieuCaPhe WHERE ID = " & id
                Thuvien.ThucThiSQL(sql)
                Thuvien.GanDL(dgvnguyenlieu, "SELECT * FROM NguyenLieuCaPhe")
            End If
        End If
    End Sub


    ' Hàm tìm kiếm nguyên liệu theo tên
    Private Sub TimKiemNguyenLieu()
        Dim keyword As String = txtsearch.Text.Trim().ToLower()

        ' Bỏ chọn dòng hiện tại nếu có
        If dgvnguyenlieu.CurrentCell IsNot Nothing Then
            dgvnguyenlieu.CurrentCell = Nothing
        End If

        Dim matchedRowsExist As Boolean = False

        For Each row As DataGridViewRow In dgvnguyenlieu.Rows
            If row.IsNewRow Then Continue For

            Dim cellValue As String = row.Cells("TenNguyenLieu").Value.ToString().Trim().ToLower()

            If Not String.IsNullOrEmpty(cellValue) AndAlso cellValue.Contains(keyword) Then
                row.Visible = True
                matchedRowsExist = True
            Else
                row.Visible = False
            End If
        Next

        ' Nếu có dòng nào khớp thì chọn dòng đầu tiên phù hợp
        If matchedRowsExist Then
            For Each row As DataGridViewRow In dgvnguyenlieu.Rows
                If row.Visible Then
                    dgvnguyenlieu.CurrentCell = row.Cells(0)
                    Exit For
                End If
            Next
        End If
    End Sub


    ' Khi click vào kính lúp
    Private Sub Pic_Search_Click(sender As Object, e As EventArgs) Handles Pic_Search.Click
        TimKiemNguyenLieu()
    End Sub

    ' Khi nhấn Enter trong ô tìm kiếm
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            TimKiemNguyenLieu()
        End If
    End Sub
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        If txtsearch.Text.Trim() = "" Then
            ' Hiện lại toàn bộ dữ liệu nếu ô tìm kiếm rỗng
            For Each row As DataGridViewRow In dgvnguyenlieu.Rows
                row.Visible = True
            Next
        End If
    End Sub
End Class