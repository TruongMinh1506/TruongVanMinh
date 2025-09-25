<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuchucnang = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuquanly = New System.Windows.Forms.ToolStripMenuItem()
        Me.tschucnang = New System.Windows.Forms.ToolStrip()
        Me.tsbmenu = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsbbackground = New System.Windows.Forms.ToolStripDropDownButton()
        Me.DefaultColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.BlueColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.GreenColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrangeColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.PurpleColor = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsbexit = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsquanly = New System.Windows.Forms.ToolStrip()
        Me.tsbproducts = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.tblwavehouse = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripButton5 = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.tblaccount = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.MenuStrip1.SuspendLayout()
        Me.tschucnang.SuspendLayout()
        Me.tsquanly.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.AutoSize = False
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuchucnang, Me.mnuquanly})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1136, 36)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuchucnang
        '
        Me.mnuchucnang.Name = "mnuchucnang"
        Me.mnuchucnang.Size = New System.Drawing.Size(93, 32)
        Me.mnuchucnang.Text = "&Chức năng"
        '
        'mnuquanly
        '
        Me.mnuquanly.Name = "mnuquanly"
        Me.mnuquanly.Size = New System.Drawing.Size(73, 32)
        Me.mnuquanly.Text = "&Quản lý"
        '
        'tschucnang
        '
        Me.tschucnang.AutoSize = False
        Me.tschucnang.ImageScalingSize = New System.Drawing.Size(52, 52)
        Me.tschucnang.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbmenu, Me.ToolStripSeparator1, Me.tsbbackground, Me.tsbexit, Me.ToolStripSeparator2})
        Me.tschucnang.Location = New System.Drawing.Point(0, 36)
        Me.tschucnang.Name = "tschucnang"
        Me.tschucnang.Size = New System.Drawing.Size(1136, 86)
        Me.tschucnang.TabIndex = 2
        Me.tschucnang.Text = "ToolStrip1"
        '
        'tsbmenu
        '
        Me.tsbmenu.AutoSize = False
        Me.tsbmenu.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsbmenu.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.cafe
        Me.tsbmenu.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbmenu.Name = "tsbmenu"
        Me.tsbmenu.Size = New System.Drawing.Size(100, 70)
        Me.tsbmenu.Text = "Menu"
        Me.tsbmenu.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsbmenu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 86)
        '
        'tsbbackground
        '
        Me.tsbbackground.AutoSize = False
        Me.tsbbackground.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DefaultColor, Me.BlueColor, Me.GreenColor, Me.OrangeColor, Me.PurpleColor})
        Me.tsbbackground.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.Itzikgur_My_Seven_Graphics_Painting_256
        Me.tsbbackground.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbbackground.Name = "tsbbackground"
        Me.tsbbackground.Size = New System.Drawing.Size(100, 70)
        Me.tsbbackground.Text = "Background"
        Me.tsbbackground.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'DefaultColor
        '
        Me.DefaultColor.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.summer__1_
        Me.DefaultColor.Name = "DefaultColor"
        Me.DefaultColor.Size = New System.Drawing.Size(181, 26)
        Me.DefaultColor.Text = "Default Color"
        '
        'BlueColor
        '
        Me.BlueColor.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.butterfly__3_
        Me.BlueColor.Name = "BlueColor"
        Me.BlueColor.Size = New System.Drawing.Size(181, 26)
        Me.BlueColor.Text = "Blue Color"
        '
        'GreenColor
        '
        Me.GreenColor.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.summer
        Me.GreenColor.Name = "GreenColor"
        Me.GreenColor.Size = New System.Drawing.Size(181, 26)
        Me.GreenColor.Text = "Green Color"
        '
        'OrangeColor
        '
        Me.OrangeColor.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.butterfly__2_
        Me.OrangeColor.Name = "OrangeColor"
        Me.OrangeColor.Size = New System.Drawing.Size(181, 26)
        Me.OrangeColor.Text = "Orange Color"
        '
        'PurpleColor
        '
        Me.PurpleColor.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.butterfly__4_
        Me.PurpleColor.Name = "PurpleColor"
        Me.PurpleColor.Size = New System.Drawing.Size(181, 26)
        Me.PurpleColor.Text = "Purple Color"
        '
        'tsbexit
        '
        Me.tsbexit.AutoSize = False
        Me.tsbexit.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsbexit.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources._Exit
        Me.tsbexit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbexit.Name = "tsbexit"
        Me.tsbexit.Size = New System.Drawing.Size(100, 70)
        Me.tsbexit.Text = "Exit"
        Me.tsbexit.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsbexit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 86)
        '
        'tsquanly
        '
        Me.tsquanly.AutoSize = False
        Me.tsquanly.ImageScalingSize = New System.Drawing.Size(52, 52)
        Me.tsquanly.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbproducts, Me.ToolStripSeparator7, Me.tblwavehouse, Me.ToolStripSeparator3, Me.ToolStripButton5, Me.ToolStripSeparator4, Me.tblaccount, Me.ToolStripSeparator6})
        Me.tsquanly.Location = New System.Drawing.Point(0, 122)
        Me.tsquanly.Name = "tsquanly"
        Me.tsquanly.Size = New System.Drawing.Size(1136, 86)
        Me.tsquanly.TabIndex = 3
        Me.tsquanly.Text = "ToolStrip2"
        '
        'tsbproducts
        '
        Me.tsbproducts.AutoSize = False
        Me.tsbproducts.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsbproducts.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.latte_art
        Me.tsbproducts.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbproducts.Name = "tsbproducts"
        Me.tsbproducts.Size = New System.Drawing.Size(100, 70)
        Me.tsbproducts.Text = "Products"
        Me.tsbproducts.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tsbproducts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(6, 86)
        '
        'tblwavehouse
        '
        Me.tblwavehouse.AutoSize = False
        Me.tblwavehouse.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tblwavehouse.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.coffee_bag
        Me.tblwavehouse.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tblwavehouse.Name = "tblwavehouse"
        Me.tblwavehouse.Size = New System.Drawing.Size(100, 70)
        Me.tblwavehouse.Text = "Wavehouse"
        Me.tblwavehouse.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tblwavehouse.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 86)
        '
        'ToolStripButton5
        '
        Me.ToolStripButton5.AutoSize = False
        Me.ToolStripButton5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripButton5.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.receipt
        Me.ToolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton5.Name = "ToolStripButton5"
        Me.ToolStripButton5.Size = New System.Drawing.Size(100, 70)
        Me.ToolStripButton5.Text = "Recelpt"
        Me.ToolStripButton5.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.ToolStripButton5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 86)
        '
        'tblaccount
        '
        Me.tblaccount.AutoSize = False
        Me.tblaccount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tblaccount.Image = Global.Quan_li_ban_hang_ca_phe.My.Resources.Resources.account
        Me.tblaccount.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tblaccount.Name = "tblaccount"
        Me.tblaccount.Size = New System.Drawing.Size(100, 70)
        Me.tblaccount.Text = "Account"
        Me.tblaccount.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.tblaccount.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 86)
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 208)
        Me.SplitContainer1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Size = New System.Drawing.Size(1136, 346)
        Me.SplitContainer1.SplitterDistance = 749
        Me.SplitContainer1.SplitterWidth = 5
        Me.SplitContainer1.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1136, 554)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.tsquanly)
        Me.Controls.Add(Me.tschucnang)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.tschucnang.ResumeLayout(False)
        Me.tschucnang.PerformLayout()
        Me.tsquanly.ResumeLayout(False)
        Me.tsquanly.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuchucnang As ToolStripMenuItem
    Friend WithEvents mnuquanly As ToolStripMenuItem
    Friend WithEvents tschucnang As ToolStrip
    Friend WithEvents tsbmenu As ToolStripButton
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents tsbexit As ToolStripButton
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsquanly As ToolStrip
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents ToolStripButton5 As ToolStripButton
    Friend WithEvents ToolStripSeparator4 As ToolStripSeparator
    Friend WithEvents tblaccount As ToolStripButton
    Friend WithEvents ToolStripSeparator6 As ToolStripSeparator
    Friend WithEvents tsbbackground As ToolStripDropDownButton
    Friend WithEvents tsbproducts As ToolStripButton
    Friend WithEvents ToolStripSeparator7 As ToolStripSeparator
    Friend WithEvents tblwavehouse As ToolStripButton
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents DefaultColor As ToolStripMenuItem
    Friend WithEvents BlueColor As ToolStripMenuItem
    Friend WithEvents GreenColor As ToolStripMenuItem
    Friend WithEvents OrangeColor As ToolStripMenuItem
    Friend WithEvents PurpleColor As ToolStripMenuItem
End Class
