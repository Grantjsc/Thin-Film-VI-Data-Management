<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MasterPanel = New System.Windows.Forms.Panel()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MenuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewDataHistoryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddAssociateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DicingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FirstBEVIToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddAssociateNameToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddDeletePartNumberToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditLotNumberToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblfooter2 = New System.Windows.Forms.Label()
        Me.lblfooter1 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MasterPanel
        '
        Me.MasterPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MasterPanel.Location = New System.Drawing.Point(0, 28)
        Me.MasterPanel.Name = "MasterPanel"
        Me.MasterPanel.Size = New System.Drawing.Size(1264, 844)
        Me.MasterPanel.TabIndex = 0
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.Control
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1264, 28)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MenuToolStripMenuItem
        '
        Me.MenuToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ViewDataHistoryToolStripMenuItem, Me.SettingsToolStripMenuItem})
        Me.MenuToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 11.0!, System.Drawing.FontStyle.Bold)
        Me.MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        Me.MenuToolStripMenuItem.Size = New System.Drawing.Size(61, 24)
        Me.MenuToolStripMenuItem.Text = "Menu"
        '
        'ViewDataHistoryToolStripMenuItem
        '
        Me.ViewDataHistoryToolStripMenuItem.Image = CType(resources.GetObject("ViewDataHistoryToolStripMenuItem.Image"), System.Drawing.Image)
        Me.ViewDataHistoryToolStripMenuItem.Name = "ViewDataHistoryToolStripMenuItem"
        Me.ViewDataHistoryToolStripMenuItem.Size = New System.Drawing.Size(205, 26)
        Me.ViewDataHistoryToolStripMenuItem.Text = "View Data History"
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddAssociateToolStripMenuItem, Me.AddAssociateNameToolStripMenuItem, Me.AddDeletePartNumberToolStripMenuItem, Me.EditLotNumberToolStripMenuItem})
        Me.SettingsToolStripMenuItem.Image = CType(resources.GetObject("SettingsToolStripMenuItem.Image"), System.Drawing.Image)
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(205, 26)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'AddAssociateToolStripMenuItem
        '
        Me.AddAssociateToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DicingToolStripMenuItem, Me.FirstBEVIToolStripMenuItem})
        Me.AddAssociateToolStripMenuItem.Name = "AddAssociateToolStripMenuItem"
        Me.AddAssociateToolStripMenuItem.Size = New System.Drawing.Size(292, 24)
        Me.AddAssociateToolStripMenuItem.Text = "Add/Delete reject type"
        Me.AddAssociateToolStripMenuItem.Visible = False
        '
        'DicingToolStripMenuItem
        '
        Me.DicingToolStripMenuItem.Name = "DicingToolStripMenuItem"
        Me.DicingToolStripMenuItem.Size = New System.Drawing.Size(148, 24)
        Me.DicingToolStripMenuItem.Text = "Dicing"
        '
        'FirstBEVIToolStripMenuItem
        '
        Me.FirstBEVIToolStripMenuItem.Name = "FirstBEVIToolStripMenuItem"
        Me.FirstBEVIToolStripMenuItem.Size = New System.Drawing.Size(148, 24)
        Me.FirstBEVIToolStripMenuItem.Text = "First BE-VI"
        '
        'AddAssociateNameToolStripMenuItem
        '
        Me.AddAssociateNameToolStripMenuItem.Name = "AddAssociateNameToolStripMenuItem"
        Me.AddAssociateNameToolStripMenuItem.Size = New System.Drawing.Size(292, 24)
        Me.AddAssociateNameToolStripMenuItem.Text = "Add/Delete associate name"
        '
        'AddDeletePartNumberToolStripMenuItem
        '
        Me.AddDeletePartNumberToolStripMenuItem.Name = "AddDeletePartNumberToolStripMenuItem"
        Me.AddDeletePartNumberToolStripMenuItem.Size = New System.Drawing.Size(292, 24)
        Me.AddDeletePartNumberToolStripMenuItem.Text = "Add/Delete part number"
        '
        'EditLotNumberToolStripMenuItem
        '
        Me.EditLotNumberToolStripMenuItem.Name = "EditLotNumberToolStripMenuItem"
        Me.EditLotNumberToolStripMenuItem.Size = New System.Drawing.Size(292, 24)
        Me.EditLotNumberToolStripMenuItem.Text = "Lot conversion / Delete lot data"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.lblfooter2)
        Me.Panel1.Controls.Add(Me.lblfooter1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 872)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1264, 39)
        Me.Panel1.TabIndex = 11
        '
        'lblfooter2
        '
        Me.lblfooter2.AutoSize = True
        Me.lblfooter2.BackColor = System.Drawing.Color.Transparent
        Me.lblfooter2.Font = New System.Drawing.Font("Nirmala UI", 6.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfooter2.ForeColor = System.Drawing.Color.Black
        Me.lblfooter2.Location = New System.Drawing.Point(7, 20)
        Me.lblfooter2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblfooter2.Name = "lblfooter2"
        Me.lblfooter2.Size = New System.Drawing.Size(166, 12)
        Me.lblfooter2.TabIndex = 119
        Me.lblfooter2.Text = "© LF Philippines - TSG 2025 (GCatapang)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblfooter1
        '
        Me.lblfooter1.AutoSize = True
        Me.lblfooter1.BackColor = System.Drawing.Color.Transparent
        Me.lblfooter1.Font = New System.Drawing.Font("Nirmala UI", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblfooter1.ForeColor = System.Drawing.Color.Black
        Me.lblfooter1.Location = New System.Drawing.Point(9, 9)
        Me.lblfooter1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblfooter1.Name = "lblfooter1"
        Me.lblfooter1.Size = New System.Drawing.Size(133, 12)
        Me.lblfooter1.TabIndex = 118
        Me.lblfooter1.Text = "LITTELFUSE PHILIPPINES INC." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 911)
        Me.Controls.Add(Me.MasterPanel)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FR4 WIA - Before SBE VI Data Management"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MasterPanel As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblfooter2 As Label
    Friend WithEvents lblfooter1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewDataHistoryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddAssociateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddAssociateNameToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DicingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FirstBEVIToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddDeletePartNumberToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditLotNumberToolStripMenuItem As ToolStripMenuItem
End Class
