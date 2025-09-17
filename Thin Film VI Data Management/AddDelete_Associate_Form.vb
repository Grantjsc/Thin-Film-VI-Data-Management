Public Class AddDelete_Associate_Form
    Private Sub AddDelete_Associate_Form_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub AddDelete_Associate_Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Load_ListofAssociate()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtFN_KeyUp(sender As Object, e As KeyEventArgs) Handles txtFN.KeyUp
        If e.KeyCode = Keys.Enter Then
            txtLN.Focus()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(txtFN.Text) Then
            MsgBox("Please enter the first name!", MsgBoxStyle.Critical)
            txtFN.Focus()

        ElseIf String.IsNullOrEmpty(txtLN.Text) Then
            MsgBox("Please enter the last name!", MsgBoxStyle.Critical)
            txtLN.Focus()
        Else
            AddNew_Associate()
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        ' Ensure the click is on the Edit button column
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "DeleteButton" Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Delete_ID = row.Cells("ID").Value
            Console.WriteLine("ID for Delete: " & Delete_ID)

            Dim result As DialogResult
            result = MessageBox.Show("Do you want to delete this data entry?", "Delete Data Entry",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                'MsgBox("Delte")

                Delete_AssociateName()

            End If

        End If
    End Sub

    Public Search_go As Boolean = False

    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        Search_go = True
    End Sub

    Private Sub txtSearch_Leave(sender As Object, e As EventArgs) Handles txtSearch.Leave
        Search_go = False
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If Search_go = True Then
            Load_ListofAssociate_TextSearch()
        End If
    End Sub
End Class