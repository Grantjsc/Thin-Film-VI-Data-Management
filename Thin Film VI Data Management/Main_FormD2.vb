Public Class Main_FormD2
    Private Sub Main_FormD2_Load(sender As Object, e As EventArgs) Handles Me.Load

        lblDicingRej.Text = ""
        lblFirstBE.Text = ""
        btnSave.Enabled = False

        'Load_Table1()
        'Load_Table2()

        Get_AssociateName_Suggestion()
        Get_Partnumber_Suggestion()
    End Sub

    Private Sub txtPartNum_Enter(sender As Object, e As EventArgs) Handles txtPartNum.Enter
        Get_Partnumber_Suggestion()
    End Sub

    Private Sub txtPartNum_KeyUp(sender As Object, e As KeyEventArgs) Handles txtPartNum.KeyUp
        If e.KeyCode = Keys.Enter Then

            txtLotNum.Focus()

        End If
    End Sub

    Private Sub txtLotNum_KeyUp(sender As Object, e As KeyEventArgs) Handles txtLotNum.KeyUp
        If e.KeyCode = Keys.Enter Then

            txtName.Focus()

        End If
    End Sub

    Private Sub txtName_KeyUp(sender As Object, e As KeyEventArgs) Handles txtName.KeyUp
        If e.KeyCode = Keys.Enter Then

            txtQtyInput.Focus()

        End If
    End Sub

    Private Sub txtName_Enter(sender As Object, e As EventArgs) Handles txtName.Enter
        Get_AssociateName_Suggestion()
    End Sub

    Private Sub txtQtyInput_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQtyInput.KeyPress
        Dim allowedChars As String = "0123456789"

        If Not Char.IsControl(e.KeyChar) AndAlso Not allowedChars.Contains(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtQtyInput_KeyUp(sender As Object, e As KeyEventArgs) Handles txtQtyInput.KeyUp
        If e.KeyCode = Keys.Enter Then
            If String.IsNullOrEmpty(txtPartNum.Text) Then
                MsgBox("Please enter the part number!", MsgBoxStyle.Critical)
                txtPartNum.Focus()

            ElseIf String.IsNullOrEmpty(txtLotNum.Text) Then
                MsgBox("Please enter the lot number!", MsgBoxStyle.Critical)
                txtLotNum.Focus()

            ElseIf String.IsNullOrEmpty(txtName.Text) Then
                MsgBox("Please enter your name!", MsgBoxStyle.Critical)
                txtName.Focus()

            Else
                'btnSave.Enabled = True
                Load_Table1()
                Load_Table2()

                'MsgBox("Please take not that press Enter key after typing the reject quantity." & vbNewLine &
                '      "This is required to automatically compute the data.", MsgBoxStyle.Information)
            End If

        End If
    End Sub

    Private Sub txtQtyInput_Leave(sender As Object, e As EventArgs) Handles txtQtyInput.Leave
        If IsNumeric(txtQtyInput.Text) Then
            Dim qty As Decimal = Decimal.Parse(txtQtyInput.Text)
            txtQtyInput.Text = qty.ToString("N0")  ' formats as 1,000
        End If
    End Sub

    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        ' Make sure it’s not a header row
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            'Dim changedColumnName As String = DataGridView1.Columns(e.ColumnIndex).Name
            'Dim newValue As Object = DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value

            'MessageBox.Show($"Column '{changedColumnName}' in Row {e.RowIndex} changed to: {newValue}")

            'LoadRejectTotals() ' from database
            ComputeRejectTotalsFromGrid() 'from DataGridView
            btnSave.Enabled = True

        End If
    End Sub

    Private Sub DataGridView2_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellValueChanged
        ' Make sure it’s not a header row
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            'Dim changedColumnName As String = DataGridView2.Columns(e.ColumnIndex).Name
            'Dim newValue As Object = DataGridView2.Rows(e.RowIndex).Cells(e.ColumnIndex).Value

            'MessageBox.Show($"Column '{changedColumnName}' in Row {e.RowIndex} changed to: {newValue}")

            'LoadRejectTotals() ' from database
            ComputeRejectTotalsFromGrid() 'from DataGridView
            btnSave.Enabled = True

        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        SaveData()

    End Sub

End Class