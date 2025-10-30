Public Class EditData_Form
    Private Sub EditData_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Get_Edit_Ref()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrEmpty(txtNewLot.Text) Then
            MsgBox("Please enter new lot number!", MsgBoxStyle.Critical)
        Else
            Dim result As DialogResult = MessageBox.Show("Do you really want to change lot number?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Update_LotNumber()
            End If

        End If
    End Sub
End Class