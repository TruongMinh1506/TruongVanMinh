Public Class frmdoimatkhau
    Private Sub btndoimatkhau_Click(sender As Object, e As EventArgs) Handles btndoimatkhau.Click
        Dim user, oldPass, newPass, confirmPass As String
        user = txttaikhoan.Text.Trim()
        oldPass = txtmatkhaucu.Text.Trim()
        newPass = txtmatkhaumoi.Text.Trim()
        confirmPass = txtnhaplai.Text.Trim()


        If user = "" Or oldPass = "" Or newPass = "" Or confirmPass = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If newPass <> confirmPass Then
            MessageBox.Show("Mật khẩu mới không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtmatkhaumoi.Clear()
            txtnhaplai.Clear()
            txtmatkhaumoi.Focus()
            Exit Sub
        End If

        ' Kiểm tra tài khoản và mật khẩu cũ có đúng không
        Dim sql As String = "SELECT * FROM TaiKhoan WHERE TenDN='" & user & "' AND MatKhau='" & oldPass & "'"
        Dim dt As DataTable = laydl(sql)

        If dt.Rows.Count = 0 Then
            MessageBox.Show("Tài khoản hoặc mật khẩu cũ không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtmatkhaucu.Clear()
            txtmatkhaumoi.Focus()
            Exit Sub
        End If

        ' Cập nhật mật khẩu mới
        sql = "UPDATE TaiKhoan SET MatKhau='" & newPass & "' WHERE TenDN='" & user & "'"
        ThucThiSQL(sql)

        MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Close()
    End Sub
End Class