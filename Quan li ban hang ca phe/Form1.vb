Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox

Public Class Form1
    Dim ucmenu1 As ucmenu
    Dim uccart1 As uccart

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tschucnang.Visible = False
        tsquanly.Visible = False

    End Sub
    Private Sub mnuchucnang_Click(sender As Object, e As EventArgs) Handles mnuchucnang.Click
        HienToolStrip(tschucnang, tsquanly, "ChucNang")
    End Sub

    Private Sub mnuquanly_Click(sender As Object, e As EventArgs) Handles mnuquanly.Click
        HienToolStrip(tschucnang, tsquanly, "QuanLy")
    End Sub

    ' Tạo menu, chọn đò uống + thanh toán
    Private Sub tsbmenu_Click(sender As Object, e As EventArgs) Handles tsbmenu.Click
        ' Xóa hết control cũ nếu có
        SplitContainer1.Panel1.Controls.Clear()
        SplitContainer1.Panel2.Controls.Clear()


        ucmenu1 = New ucmenu()
        ucmenu1.Dock = DockStyle.Fill
        SplitContainer1.Panel1.Controls.Add(ucmenu1)


        uccart1 = New uccart()
        uccart1.Dock = DockStyle.Fill
        SplitContainer1.Panel2.Controls.Add(uccart1)

        AddHandler ucmenu1.ChonMon, AddressOf ThemVaoGio
    End Sub
    Private Sub ThemVaoGio(MaMon As String, TenMon As String, Gia As Integer, soLuong As Integer)
        If uccart1 IsNot Nothing Then
            uccart1.ThemMon(MaMon, TenMon, Gia, soLuong)
        End If
    End Sub

    Private Sub tsbproducts_Click(sender As Object, e As EventArgs) Handles tsbproducts.Click
        frmproducts.ShowDialog()
    End Sub

    Private Sub tblwavehouse_Click(sender As Object, e As EventArgs) Handles tblwavehouse.Click
        frmnguyenlieu.Show()
    End Sub

    Private Sub tblaccount_Click(sender As Object, e As EventArgs) Handles tblaccount.Click
        frmdoimatkhau.Show()
    End Sub

    Private Sub DoiMauNen(ctrl As Control, mau As Color)
        ' Bỏ qua các control không muốn đổi màu nền
        If Not (TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is Button OrElse
            TypeOf ctrl Is Label OrElse TypeOf ctrl Is DataGridView OrElse
            TypeOf ctrl Is ComboBox OrElse TypeOf ctrl Is ListBox OrElse
            TypeOf ctrl Is PictureBox) Then
            ctrl.BackColor = mau
        End If

        ' Đệ quy đổi màu cho các control con
        For Each child As Control In ctrl.Controls
            DoiMauNen(child, mau)
        Next
    End Sub

    'Đỏi màu nền cho Background
    Private Sub DefaultColor_Click(sender As Object, e As EventArgs) Handles DefaultColor.Click
        DoiMauNen(Me, Color.FromArgb(119, 136, 153)) ' Light Slate Gray
    End Sub

    Private Sub BlueColor_Click(sender As Object, e As EventArgs) Handles BlueColor.Click
        DoiMauNen(Me, Color.FromArgb(95, 158, 160)) ' Cadet Blue
    End Sub

    Private Sub GreenColor_Click(sender As Object, e As EventArgs) Handles GreenColor.Click
        DoiMauNen(Me, Color.FromArgb(143, 188, 143)) ' Dark Sea Green
    End Sub

    Private Sub OrangeColor_Click(sender As Object, e As EventArgs) Handles OrangeColor.Click
        DoiMauNen(Me, Color.FromArgb(205, 133, 63)) ' Peru (tông cam đất tối)
    End Sub

    Private Sub PurpleColor_Click(sender As Object, e As EventArgs) Handles PurpleColor.Click
        DoiMauNen(Me, Color.FromArgb(147, 112, 219)) ' Medium Purple (tối hơn Lavender)
    End Sub

    Private Sub tsbexit_Click(sender As Object, e As EventArgs) Handles tsbexit.Click
        Me.Close()
    End Sub

    'Thoát chương trình phần Exit
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click
        frmlichsubanhang.Show()
    End Sub

End Class
