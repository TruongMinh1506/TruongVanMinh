<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmlichsubanhang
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Pic_Search2 = New System.Windows.Forms.PictureBox()
        Me.lblrecelpt = New System.Windows.Forms.Label()
        Me.txtsearch2 = New System.Windows.Forms.TextBox()
        Me.dgvlichsubanhang = New System.Windows.Forms.DataGridView()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.Pic_Search2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvlichsubanhang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.TableLayoutPanel1.ColumnCount = 4
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.77778!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.88889!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.Controls.Add(Me.Pic_Search2, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lblrecelpt, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.txtsearch2, 2, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.29032!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.70968!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(735, 62)
        Me.TableLayoutPanel1.TabIndex = 90
        '
        'Pic_Search2
        '
        Me.Pic_Search2.Dock = System.Windows.Forms.DockStyle.Right
        Me.Pic_Search2.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources._3d_magnifier
        Me.Pic_Search2.Location = New System.Drawing.Point(268, 3)
        Me.Pic_Search2.Name = "Pic_Search2"
        Me.Pic_Search2.Size = New System.Drawing.Size(55, 32)
        Me.Pic_Search2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Pic_Search2.TabIndex = 92
        Me.Pic_Search2.TabStop = False
        '
        'lblrecelpt
        '
        Me.lblrecelpt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblrecelpt.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecelpt.ForeColor = System.Drawing.Color.Gold
        Me.lblrecelpt.Location = New System.Drawing.Point(3, 0)
        Me.lblrecelpt.Name = "lblrecelpt"
        Me.lblrecelpt.Size = New System.Drawing.Size(198, 38)
        Me.lblrecelpt.TabIndex = 89
        Me.lblrecelpt.Text = "Recelpt"
        Me.lblrecelpt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtsearch2
        '
        Me.txtsearch2.Dock = System.Windows.Forms.DockStyle.Left
        Me.txtsearch2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch2.Location = New System.Drawing.Point(329, 3)
        Me.txtsearch2.Multiline = True
        Me.txtsearch2.Name = "txtsearch2"
        Me.txtsearch2.Size = New System.Drawing.Size(194, 32)
        Me.txtsearch2.TabIndex = 90
        '
        'dgvlichsubanhang
        '
        Me.dgvlichsubanhang.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.dgvlichsubanhang.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvlichsubanhang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(20, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.AntiqueWhite
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.PaleTurquoise
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Red
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvlichsubanhang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvlichsubanhang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(20, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Orange
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvlichsubanhang.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvlichsubanhang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvlichsubanhang.EnableHeadersVisualStyles = False
        Me.dgvlichsubanhang.Location = New System.Drawing.Point(0, 62)
        Me.dgvlichsubanhang.Name = "dgvlichsubanhang"
        Me.dgvlichsubanhang.RowHeadersVisible = False
        Me.dgvlichsubanhang.Size = New System.Drawing.Size(735, 435)
        Me.dgvlichsubanhang.TabIndex = 91
        '
        'frmlichsubanhang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(735, 497)
        Me.Controls.Add(Me.dgvlichsubanhang)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Name = "frmlichsubanhang"
        Me.Text = "frmlichsubanhang"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        CType(Me.Pic_Search2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvlichsubanhang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Pic_Search2 As PictureBox
    Friend WithEvents lblrecelpt As Label
    Friend WithEvents txtsearch2 As TextBox
    Friend WithEvents dgvlichsubanhang As DataGridView
End Class
