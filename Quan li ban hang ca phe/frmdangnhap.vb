Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView

Public Class frmdangnhap
    Inherits System.Windows.Forms.Form
    Public daTaiKhoan As DataTable

    Private Sub btndangnhap_Click(sender As Object, e As EventArgs) Handles btndangnhap.Click
        Me.AcceptButton = btndangnhap

        Dim user, pass As String
        user = txttaikhoan.Text.Trim()
        pass = txtmatkhau.Text.Trim()

        sql = "Select * from TaiKhoan where TenDN='" & user & "' and MatKhau='" & pass & "'"
        daTaiKhoan = laydl(sql)

        If daTaiKhoan.Rows.Count > 0 Then
            tenDN = daTaiKhoan.Rows(0).Item("TenDN")
            MatKhau = daTaiKhoan.Rows(0).Item("MatKhau")
            HoTen = daTaiKhoan.Rows(0).Item("HoTen")
            Me.DialogResult = DialogResult.OK


            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            Me.DialogResult = DialogResult.OK

        Else
            MessageBox.Show("Sai thông tin đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txttaikhoan.Clear()
            txtmatkhau.Clear()
            txttaikhoan.Focus()

        End If
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Me.Close()
    End Sub
    Private Sub frmdangnhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtmatkhau.PasswordChar = "*"
        Me.AcceptButton = btndangnhap
        Me.CancelButton = btnthoat
    End Sub
End Class