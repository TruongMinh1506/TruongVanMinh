<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmthemnguyenlieu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtdonvi = New System.Windows.Forms.TextBox()
        Me.lbltimkiem = New System.Windows.Forms.Label()
        Me.txtsoluong = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txttennl = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnaccept = New System.Windows.Forms.Button()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txtdonvi
        '
        Me.txtdonvi.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtdonvi.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdonvi.Location = New System.Drawing.Point(117, 253)
        Me.txtdonvi.Multiline = True
        Me.txtdonvi.Name = "txtdonvi"
        Me.txtdonvi.Size = New System.Drawing.Size(193, 33)
        Me.txtdonvi.TabIndex = 48
        Me.txtdonvi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lbltimkiem
        '
        Me.lbltimkiem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltimkiem.Location = New System.Drawing.Point(117, 225)
        Me.lbltimkiem.Name = "lbltimkiem"
        Me.lbltimkiem.Size = New System.Drawing.Size(193, 25)
        Me.lbltimkiem.TabIndex = 49
        Me.lbltimkiem.Text = "Đơn vị"
        Me.lbltimkiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtsoluong
        '
        Me.txtsoluong.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtsoluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsoluong.Location = New System.Drawing.Point(117, 176)
        Me.txtsoluong.Multiline = True
        Me.txtsoluong.Name = "txtsoluong"
        Me.txtsoluong.Size = New System.Drawing.Size(193, 33)
        Me.txtsoluong.TabIndex = 51
        Me.txtsoluong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(117, 148)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(193, 25)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Số lượng nhập vào"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txttennl
        '
        Me.txttennl.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txttennl.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttennl.Location = New System.Drawing.Point(117, 98)
        Me.txttennl.Multiline = True
        Me.txttennl.Name = "txttennl"
        Me.txttennl.Size = New System.Drawing.Size(193, 33)
        Me.txttennl.TabIndex = 53
        Me.txttennl.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(120, 70)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(193, 25)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "Tên nguyên liệu"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnaccept
        '
        Me.btnaccept.BackColor = System.Drawing.Color.AntiqueWhite
        Me.btnaccept.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaccept.Location = New System.Drawing.Point(181, 329)
        Me.btnaccept.Name = "btnaccept"
        Me.btnaccept.Size = New System.Drawing.Size(107, 34)
        Me.btnaccept.TabIndex = 55
        Me.btnaccept.Text = "ACCEPT"
        Me.btnaccept.UseVisualStyleBackColor = False
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.Color.AntiqueWhite
        Me.btncancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncancel.Location = New System.Drawing.Point(313, 329)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(107, 34)
        Me.btncancel.TabIndex = 56
        Me.btncancel.Text = "CANCEL"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(3, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(265, 25)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Thêm nguyên liệu vào kho"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmthemnguyenlieu
        '
        Me.AcceptButton = Me.btnaccept
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SandyBrown
        Me.ClientSize = New System.Drawing.Size(432, 388)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btnaccept)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txttennl)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtsoluong)
        Me.Controls.Add(Me.lbltimkiem)
        Me.Controls.Add(Me.txtdonvi)
        Me.Name = "frmthemnguyenlieu"
        Me.Text = "frmthemnguyenlieu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtdonvi As TextBox
    Friend WithEvents lbltimkiem As Label
    Friend WithEvents txtsoluong As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txttennl As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnaccept As Button
    Friend WithEvents btncancel As Button
    Friend WithEvents Label3 As Label
End Class
