<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class uccart
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uccart))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.dgvgiohang = New System.Windows.Forms.DataGridView()
        Me.txtsodt = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txttenkhachhang = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnxoagiohang = New System.Windows.Forms.Button()
        Me.btnthanhtoan = New System.Windows.Forms.Button()
        Me.lbltongtien = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtpayment = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.dgvgiohang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.DarkSlateGray
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.dgvgiohang, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.txtsodt, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.txttenkhachhang, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Label4, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.btnxoagiohang, 2, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.btnthanhtoan, 0, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.lbltongtien, 1, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.txtpayment, 1, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 10
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.886576!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.10302!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.930641!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.930641!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.930641!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.930641!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.930641!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.468279!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.989407!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.899512!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(565, 569)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'dgvgiohang
        '
        Me.dgvgiohang.BackgroundColor = System.Drawing.Color.LightBlue
        Me.dgvgiohang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.TableLayoutPanel1.SetColumnSpan(Me.dgvgiohang, 3)
        Me.dgvgiohang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvgiohang.Location = New System.Drawing.Point(3, 53)
        Me.dgvgiohang.Name = "dgvgiohang"
        Me.dgvgiohang.RowHeadersWidth = 51
        Me.dgvgiohang.Size = New System.Drawing.Size(559, 170)
        Me.dgvgiohang.TabIndex = 22
        '
        'txtsodt
        '
        Me.txtsodt.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtsodt.Dock = System.Windows.Forms.DockStyle.Top
        Me.txtsodt.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsodt.Location = New System.Drawing.Point(144, 346)
        Me.txtsodt.Multiline = True
        Me.txtsodt.Name = "txtsodt"
        Me.txtsodt.Size = New System.Drawing.Size(276, 23)
        Me.txtsodt.TabIndex = 1
        Me.txtsodt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.NavajoWhite
        Me.Label3.Location = New System.Drawing.Point(144, 306)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(276, 37)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "Số ĐT"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txttenkhachhang
        '
        Me.txttenkhachhang.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txttenkhachhang.Dock = System.Windows.Forms.DockStyle.Top
        Me.txttenkhachhang.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttenkhachhang.Location = New System.Drawing.Point(144, 268)
        Me.txttenkhachhang.Multiline = True
        Me.txttenkhachhang.Name = "txttenkhachhang"
        Me.txttenkhachhang.Size = New System.Drawing.Size(276, 23)
        Me.txttenkhachhang.TabIndex = 0
        Me.txttenkhachhang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.NavajoWhite
        Me.Label4.Location = New System.Drawing.Point(144, 232)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(276, 33)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Tên khách hàng"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnxoagiohang
        '
        Me.btnxoagiohang.BackColor = System.Drawing.Color.DarkRed
        Me.btnxoagiohang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnxoagiohang.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoagiohang.ForeColor = System.Drawing.Color.LightGoldenrodYellow
        Me.btnxoagiohang.Location = New System.Drawing.Point(426, 517)
        Me.btnxoagiohang.Name = "btnxoagiohang"
        Me.btnxoagiohang.Size = New System.Drawing.Size(136, 49)
        Me.btnxoagiohang.TabIndex = 21
        Me.btnxoagiohang.Text = "Xóa giỏ hàng"
        Me.btnxoagiohang.UseVisualStyleBackColor = False
        '
        'btnthanhtoan
        '
        Me.btnthanhtoan.BackColor = System.Drawing.Color.DarkRed
        Me.btnthanhtoan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnthanhtoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthanhtoan.ForeColor = System.Drawing.Color.LightGoldenrodYellow
        Me.btnthanhtoan.Location = New System.Drawing.Point(3, 517)
        Me.btnthanhtoan.Name = "btnthanhtoan"
        Me.btnthanhtoan.Size = New System.Drawing.Size(135, 49)
        Me.btnthanhtoan.TabIndex = 20
        Me.btnthanhtoan.Text = "Thanh Toán"
        Me.btnthanhtoan.UseVisualStyleBackColor = False
        '
        'lbltongtien
        '
        Me.lbltongtien.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltongtien.ForeColor = System.Drawing.Color.OrangeRed
        Me.lbltongtien.Location = New System.Drawing.Point(144, 463)
        Me.lbltongtien.Name = "lbltongtien"
        Me.lbltongtien.Size = New System.Drawing.Size(276, 51)
        Me.lbltongtien.TabIndex = 15
        Me.lbltongtien.Text = "Tổng tiền"
        Me.lbltongtien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.NavajoWhite
        Me.Label2.Location = New System.Drawing.Point(144, 382)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(276, 33)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Tiền thanh toán"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtpayment
        '
        Me.txtpayment.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtpayment.Dock = System.Windows.Forms.DockStyle.Top
        Me.txtpayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpayment.Location = New System.Drawing.Point(144, 424)
        Me.txtpayment.Multiline = True
        Me.txtpayment.Name = "txtpayment"
        Me.txtpayment.Size = New System.Drawing.Size(276, 23)
        Me.txtpayment.TabIndex = 2
        Me.txtpayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Gold
        Me.Label1.Location = New System.Drawing.Point(144, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(276, 50)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Cart"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'PrintDocument1
        '
        '
        'uccart
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSlateGray
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "uccart"
        Me.Size = New System.Drawing.Size(565, 569)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        CType(Me.dgvgiohang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents dgvgiohang As DataGridView
    Friend WithEvents txttenkhachhang As TextBox
    Friend WithEvents txtsodt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lbltongtien As Label
    Friend WithEvents btnthanhtoan As Button
    Friend WithEvents btnxoagiohang As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpayment As TextBox
End Class
