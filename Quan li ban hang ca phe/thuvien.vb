Imports System.Data.SqlClient
Imports System.Security.Cryptography
Module Thuvien
    Public cnn As SqlConnection
    Public cmd As SqlCommand
    Public sql As String
    Public da As SqlDataAdapter
    Public dt As DataTable
    Public tenDN, MatKhau, HoTen As String
    Public CurrentColor As Color = SystemColors.Control

    Public Function ketnoi() As SqlConnection
        cnn = New SqlConnection("Data Source=.\SQLEXPRESS;Initial Catalog=QLBHCF;Integrated Security=True;Encrypt=False")
        Return cnn
    End Function
    Public Function laydl(sql As String) As DataTable
        Dim dt As New DataTable()
        Try
            Dim cnn As SqlConnection = ketnoi()
            Dim da As New SqlDataAdapter(sql, cnn)
            da.Fill(dt)
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lấy dữ liệu: " & ex.Message)
        End Try
        Return dt
    End Function

    Public Sub GanDL(dgvName As DataGridView, sql As String)
        dgvName.DataSource = laydl(sql)
    End Sub

    Public Sub HienToolStrip(tool1 As ToolStrip, tool2 As ToolStrip, loai As String)
        If loai = "ChucNang" Then
            tool1.Visible = True
            tool2.Visible = False
        ElseIf loai = "QuanLy" Then
            tool1.Visible = False
            tool2.Visible = True
        End If
    End Sub

    Public Function LayDoUongTheoMa(ma As String) As DataRow
        Dim dt As DataTable = laydl("SELECT * FROM DoUong WHERE MaDoUong = '" & ma & "'")
        If dt.Rows.Count > 0 Then
            Return dt.Rows(0)
        Else
            Return Nothing
        End If
    End Function

    Public Sub ThucThiSQL(sql As String)
        Try
            Dim cnn As SqlConnection = ketnoi()
            Dim cmd As New SqlCommand(sql, cnn)
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thực thi: " & ex.Message)
        End Try
    End Sub
    Public Sub DoiMauNen(form As Form, mau As Color)
        CurrentColor = mau
        DoiMauControl(form, mau)
    End Sub

    ' Đệ quy đổi màu cho tất cả controls
    Private Sub DoiMauControl(ctrl As Control, mau As Color)
        ctrl.BackColor = mau
        For Each child As Control In ctrl.Controls
            DoiMauControl(child, mau)
        Next
    End Sub

End Module