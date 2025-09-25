Imports System.Data.SqlClient

Public Class frmthemnguyenlieu

    Private Sub btnaccept_Click(sender As Object, e As EventArgs) Handles btnaccept.Click
        Dim tenNL As String = txttennl.Text.Trim()
        Dim soLuong As Integer = Integer.Parse(txtsoluong.Text)
        Dim donVi As String = txtdonvi.Text.Trim()

        Dim sql As String = "INSERT INTO NguyenLieuCaPhe (TenNguyenLieu, SoLuong, DonVi) 
                             VALUES (N'" & tenNL & "'," & soLuong & ", N'" & donVi & "')"

        Try
            Dim cnn As SqlConnection = Thuvien.ketnoi()
            Dim cmd As New SqlCommand(sql, cnn)
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()

            MessageBox.Show("Thêm nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txttennl.Clear()
            txtsoluong.Clear()
            txtdonvi.Clear()

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.Close()
    End Sub

    Private Sub frmthemnguyenlieu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnaccept
        Me.CancelButton = btncancel
    End Sub
End Class