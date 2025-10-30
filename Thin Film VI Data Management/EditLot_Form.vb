Public Class EditLot_Form
    Private Sub EditLot_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Public Search_go As Boolean = False
    Private Sub cboSearch_SelectedValueChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedValueChanged
        Search_go = True
        txtSearch.Clear()

        DataGridView1.DataSource = Nothing
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()

        Select Case cboSearch.Text

            Case "Part #"
                btnReload.Visible = True
            Case "Lot #"
                btnReload.Visible = False
        End Select

        txtSearch.Focus()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If Not String.IsNullOrEmpty(txtSearch.Text) And Search_go = False Then
            MsgBox("Please select a search category", MsgBoxStyle.Critical)
            cboSearch.Focus()
            txtSearch.Clear()
        End If
    End Sub
    Public Remind As Boolean = False
    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter

        If String.IsNullOrEmpty(txtSearch.Text) And Search_go = False Then
            MsgBox("Please select a search category", MsgBoxStyle.Critical)
            cboSearch.Focus()
            txtSearch.Clear()
        Else
            Select Case cboSearch.Text

                Case "Part #"

                    If Remind = False Then
                        MsgBox("The starting data consists of only 20 items." & vbNewLine &
                           "Please click the Reload All button to view all data", MsgBoxStyle.Information)
                        Remind = True
                    End If

                    Get_Partnumber_Suggestion_EditForm()
                Case "Lot #"
                    Get_LotNumber_Suggestion_EditForm()

                    'Case "Combi (PN - LN)"
                    '    Get_PartnumberCombi_Suggestion_EditForm()
            End Select
        End If

    End Sub

    Private Sub txtSearch_KeyUp(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyUp
        If e.KeyCode = Keys.Enter Then
            Select Case cboSearch.Text

                Case "Part #"
                    Loading_Form.Show()
                    Loading_Form.Refresh()

                    EditForm_Data_WithLimit("Part_Num")

                    Loading_Form.Close()
                Case "Lot #"
                    Loading_Form.Show()
                    Loading_Form.Refresh()

                    EditForm_Data_NoLimit("Lot_Num")

                    Loading_Form.Close()

                Case Nothing

                    MsgBox("Please enter data to search!", MsgBoxStyle.Critical)

            End Select
        End If
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Select Case cboSearch.Text

            Case "Part #"
                Loading_Form.Show()
                Loading_Form.Refresh()

                EditForm_Data_NoLimit("Part_Num")

                Loading_Form.Close()
            Case "Lot #"
                Loading_Form.Show()
                Loading_Form.Refresh()

                EditForm_Data_NoLimit("Lot_Num")

                Loading_Form.Close()

            Case Nothing

                MsgBox("Please enter data to search!", MsgBoxStyle.Critical)

        End Select
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        EditData_Form.ShowDialog()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Ensure the click is on the Edit button column
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "DeleteButton" Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Delete_Ref_Date = row.Cells("DateTime").Value
            Delete_Ref_Name = row.Cells("AssociateName").Value
            Delete_Ref_PN = row.Cells("Part_Num").Value
            Delete_Ref_LN = row.Cells("Lot_Num").Value
            Console.WriteLine("Date: " & Delete_Ref_Date & vbNewLine &
                              "Name: " & Delete_Ref_Name & vbNewLine &
                              "Part number: " & Delete_Ref_PN & vbNewLine &
                              "Lot number: " & Delete_Ref_LN)

            Dim result As DialogResult
            result = MessageBox.Show("Do you want to delete this data entry?", "Delete Data Entry",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                'MsgBox("Delte")

                Delete_LotData()

            End If

        End If
    End Sub
End Class