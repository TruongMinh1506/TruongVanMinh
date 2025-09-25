Imports Microsoft.VisualBasic.Devices
Imports System.Data.SqlClient
Public Class frmproducts
    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtsearch.Text = ""

        For rowIndex As Integer = 1 To tblproducts.RowCount - 1
            For col As Integer = 0 To tblproducts.ColumnCount - 1
                Dim ctrl = tblproducts.GetControlFromPosition(col, rowIndex)
                If ctrl IsNot Nothing Then
                    ctrl.Visible = True
                End If
            Next
        Next

    End Sub

    Private Sub Pic_Search_Click(sender As Object, e As EventArgs) Handles Pic_Search.Click
        Dim keyword As String = txtsearch.Text.Trim().ToLower()
        If keyword = "" Then
            MessageBox.Show("Vui lòng nhập mã hoặc tên sản phẩm.")
            Exit Sub
        End If

        Dim foundRowIndex As Integer = -1

        ' Duyệt qua các dòng sản phẩm (bắt đầu từ dòng 2)
        For rowIndex As Integer = 2 To tblproducts.RowCount - 1
            Dim lblMa = TryCast(tblproducts.GetControlFromPosition(1, rowIndex), Label)
            Dim lblTen = TryCast(tblproducts.GetControlFromPosition(2, rowIndex), Label)

            If lblMa IsNot Nothing AndAlso lblTen IsNot Nothing Then
                Dim ma = lblMa.Text.ToLower()
                Dim ten = lblTen.Text.ToLower()
                Dim match = ma.Contains(keyword) OrElse ten.Contains(keyword)

                If match Then
                    foundRowIndex = rowIndex
                End If

                ' Ẩn hoặc hiện dòng
                For col = 0 To tblproducts.ColumnCount - 1
                    Dim ctrl = tblproducts.GetControlFromPosition(col, rowIndex)
                    If ctrl IsNot Nothing Then
                        ctrl.Visible = match
                    End If
                Next
            End If
        Next

        ' Nếu tìm thấy và không phải dòng 2 -> chuyển lên dòng 2
        If foundRowIndex <> -1 AndAlso foundRowIndex <> 2 Then
            For col = 0 To tblproducts.ColumnCount - 1
                Dim ctrl = tblproducts.GetControlFromPosition(col, foundRowIndex)
                If ctrl IsNot Nothing Then
                    tblproducts.Controls.Remove(ctrl)
                    tblproducts.Controls.Add(ctrl, col, 2)
                End If
            Next
        End If
    End Sub
End Class