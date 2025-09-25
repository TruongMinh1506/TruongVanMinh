Public Class ucmenu
    Public Event ChonMon(ma As String, ten As String, gia As Integer, soLuong As Integer)

    Private Sub Pic_Americano_Click(sender As Object, e As EventArgs) Handles Pic_Americano.Click, lbl_Americano.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF001")
        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly Americano?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub Pic_Cappuccino_Click(sender As Object, e As EventArgs) Handles Pic_Cappuccino.Click, lbl_Cappuccino.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF002")
        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly Cappuccino?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub Pic_FilterCoffee_Click(sender As Object, e As EventArgs) Handles Pic_FilterCoffee.Click, lbl_FileterCoffee.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF003")

        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly FilterCoffee?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub Pic_MilkCoffee_Click(sender As Object, e As EventArgs) Handles Pic_MilkCoffee.Click, lbl_MilkCoffee.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF004")

        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly MilkCoffee?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub Pic_CoffeeSmoothie_Click(sender As Object, e As EventArgs) Handles Pic_CoffeeSmoothie.Click, lbl_CoffeeSmoothie.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF005")

        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly CoffeeSmoothie?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub Pic_CafeLatte_Click(sender As Object, e As EventArgs) Handles Pic_CafeLatte.Click, lbl_CafeLatte.Click
        Dim dr As DataRow = LayDoUongTheoMa("CF006")

        If dr IsNot Nothing Then
            Dim input = InputBox("Bạn muốn gọi bao nhiêu ly CafeLatte?", "Số lượng", "1")

            Dim soLuong As Integer
            If Integer.TryParse(input, soLuong) AndAlso soLuong > 0 Then
                ' Gọi sự kiện và truyền số lượng
                RaiseEvent ChonMon(dr("MaDoUong").ToString(), dr("TenDoUong").ToString(), CInt(dr("Gia")), soLuong)
            Else
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

End Class
