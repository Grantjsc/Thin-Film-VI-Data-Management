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

    Private Sub AddAssociateNameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddAssociateNameToolStripMenuItem.Click
        ShowAddDeleteAssociateForm()
    End Sub

    Private Sub DicingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DicingToolStripMenuItem.Click
        RejectType_For_FormLoad = 1 ' Dicing
        ShowAddDelete_RejectTypeForm()
    End Sub

    Private Sub FirstBEVIToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FirstBEVIToolStripMenuItem.Click
        RejectType_For_FormLoad = 2 ' First BE-VI
        ShowAddDelete_RejectTypeForm()
    End Sub

    Private Sub AddDeletePartNumberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddDeletePartNumberToolStripMenuItem.Click
        ShowAddDelete_PNForm()
    End Sub
End Class
