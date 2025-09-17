Imports System.Runtime.InteropServices

Public Class History_Form
    Private Sub History_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Get_PartnumberCombi_Suggestion()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        Get_PartnumberCombi_Suggestion()
    End Sub

    'Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
    '    If String.IsNullOrEmpty(txtSearch.Text) Then
    '        DataGridView1.DataSource = Nothing
    '        DataGridView1.Rows.Clear()
    '    End If
    'End Sub

    Private Sub txtSearch_KeyUp(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyUp
        If e.KeyCode = Keys.Enter Then

            Dim combined As String = txtSearch.Text
            Dim parts() As String = combined.Split(New String() {" || "}, StringSplitOptions.None)

            If parts.Length >= 2 Then
                Dim partNumber As String = parts(0).Trim()
                Dim lotNumber As String = parts(1).Trim()

                ' Assign to your public variables
                History_PartNum = partNumber
                History_LotNum = lotNumber

                'MessageBox.Show($"Part={partNumber}, Lot={lotNumber}")

                GetHistory()

            Else
                MessageBox.Show("Invalid format. Expected 'Part number || Lot number'.")
            End If
        End If
    End Sub
End Class