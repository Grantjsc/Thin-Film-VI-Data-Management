Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Show_MainFormD2()
        'Show_MainForm()
        'Show_MainFormD3()
    End Sub

    Private Sub ViewDataHistoryToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewDataHistoryToolStripMenuItem.Click
        ShowHistory2()
    End Sub

    Public Setting_ID As Integer

    Private Sub AddAssociateNameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddAssociateNameToolStripMenuItem.Click
        Setting_ID = 1
        'ShowAddDeleteAssociateForm()
        PassSetting_Form.ShowDialog()
    End Sub

    Private Sub AddDeletePartNumberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddDeletePartNumberToolStripMenuItem.Click
        Setting_ID = 2
        'ShowAddDelete_PNForm()
        PassSetting_Form.ShowDialog()
    End Sub

    Private Sub EditLotNumberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditLotNumberToolStripMenuItem.Click
        Setting_ID = 3
        'ShowAddDelete_PNForm()
        PassSetting_Form.ShowDialog()
    End Sub

    Private Sub DicingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DicingToolStripMenuItem.Click
        RejectType_For_FormLoad = 1 ' Dicing
        ShowAddDelete_RejectTypeForm()
    End Sub

    Private Sub FirstBEVIToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FirstBEVIToolStripMenuItem.Click
        RejectType_For_FormLoad = 2 ' First BE-VI
        ShowAddDelete_RejectTypeForm()
    End Sub

End Class
