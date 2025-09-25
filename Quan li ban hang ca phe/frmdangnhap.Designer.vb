<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmdangnhap
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btndangnhap = New System.Windows.Forms.Button()
        Me.txtmatkhau = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txttaikhoan = New System.Windows.Forms.TextBox()
        Me.lbltaikhoan = New System.Windows.Forms.Label()
        Me.lbldangnhap = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnthoat
        '
        Me.btnthoat.BackColor = System.Drawing.Color.Linen
        Me.btnthoat.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.ForeColor = System.Drawing.Color.Chocolate
        Me.btnthoat.Location = New System.Drawing.Point(575, 311)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(116, 38)
        Me.btnthoat.TabIndex = 4
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = False
        '
        'btndangnhap
        '
        Me.btndangnhap.BackColor = System.Drawing.Color.Linen
        Me.btndangnhap.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndangnhap.ForeColor = System.Drawing.Color.Chocolate
        Me.btndangnhap.Location = New System.Drawing.Point(400, 311)
        Me.btndangnhap.Name = "btndangnhap"
        Me.btndangnhap.Size = New System.Drawing.Size(116, 38)
        Me.btndangnhap.TabIndex = 3
        Me.btndangnhap.Text = "Đăng nhập"
        Me.btndangnhap.UseVisualStyleBackColor = False
        '
        'txtmatkhau
        '
        Me.txtmatkhau.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmatkhau.Location = New System.Drawing.Point(505, 229)
        Me.txtmatkhau.Multiline = True
        Me.txtmatkhau.Name = "txtmatkhau"
        Me.txtmatkhau.Size = New System.Drawing.Size(205, 33)
        Me.txtmatkhau.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SaddleBrown
        Me.Label1.Location = New System.Drawing.Point(374, 229)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 33)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Mật khẩu:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txttaikhoan
        '
        Me.txttaikhoan.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttaikhoan.Location = New System.Drawing.Point(505, 168)
        Me.txttaikhoan.Multiline = True
        Me.txttaikhoan.Name = "txttaikhoan"
        Me.txttaikhoan.Size = New System.Drawing.Size(205, 33)
        Me.txttaikhoan.TabIndex = 1
        '
        'lbltaikhoan
        '
        Me.lbltaikhoan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltaikhoan.ForeColor = System.Drawing.Color.SaddleBrown
        Me.lbltaikhoan.Location = New System.Drawing.Point(374, 168)
        Me.lbltaikhoan.Name = "lbltaikhoan"
        Me.lbltaikhoan.Size = New System.Drawing.Size(125, 33)
        Me.lbltaikhoan.TabIndex = 22
        Me.lbltaikhoan.Text = "Tài khoản:"
        Me.lbltaikhoan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbldangnhap
        '
        Me.lbldangnhap.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldangnhap.ForeColor = System.Drawing.Color.SaddleBrown
        Me.lbldangnhap.Location = New System.Drawing.Point(416, 66)
        Me.lbldangnhap.Name = "lbldangnhap"
        Me.lbldangnhap.Size = New System.Drawing.Size(261, 51)
        Me.lbldangnhap.TabIndex = 21
        Me.lbldangnhap.Text = "Đăng nhập"
        Me.lbldangnhap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.quan_cafe_ngon_view_dep_ton_that_thuyet3_768x768
        Me.PictureBox1.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(337, 371)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 28
        Me.PictureBox1.TabStop = False
        '
        'frmdangnhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(722, 395)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btndangnhap)
        Me.Controls.Add(Me.txtmatkhau)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txttaikhoan)
        Me.Controls.Add(Me.lbltaikhoan)
        Me.Controls.Add(Me.lbldangnhap)
        Me.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Name = "frmdangnhap"
        Me.Text = "frmdangnhap"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnthoat As Button
    Friend WithEvents btndangnhap As Button
    Friend WithEvents txtmatkhau As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txttaikhoan As TextBox
    Friend WithEvents lbltaikhoan As Label
    Friend WithEvents lbldangnhap As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
