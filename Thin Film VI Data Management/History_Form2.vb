Imports System.Threading

Public Class History_Form2

    Public Go As Boolean = False

    Private Sub History_Form2_Load(sender As Object, e As EventArgs) Handles Me.Load
        dtpStartDate.Value = Date.Now
        dtpEndDate.Value = Date.Now
        btnExport.Enabled = False

        dtpStartTime.Format = DateTimePickerFormat.Custom
        dtpStartTime.CustomFormat = "hh:mm tt"  ' Or use "hh:mm tt" for 12-hour format
        dtpStartTime.ShowUpDown = True       ' Hides the calendar and shows up/down buttons

        dtpEndTime.Format = DateTimePickerFormat.Custom
        dtpEndTime.CustomFormat = "hh:mm tt"  ' Or use "hh:mm tt" for 12-hour format
        dtpEndTime.ShowUpDown = True       ' Hides the calendar and shows up/down buttons

        Get_PartnumberCombi_Suggestion_History2()

        SUM_Button = 1
        History2_SearchTriggger()
        'Show_Data_ByDate
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Go = True
        If dtpEndDate.Value < dtpStartDate.Value Then
            MsgBox("End date must not be earlier than start date!", MessageBoxIcon.Error)
        Else

            txtSearch.Clear()

            Select Case SUM_Button
                Case 1 'SUM

                    Loading_Form.Show()
                    Loading_Form.Refresh()

                    Show_Data_ByDate_SUM()

                    Loading_Form.Close()

                Case 2 'Per-Quad

                    Loading_Form.Show()
                    Loading_Form.Refresh()

                    DataGridView1.DataSource = Nothing
                    DataGridView1.Rows.Clear()

                    Show_Data_ByDate()

                    Loading_Form.Close()

            End Select
        End If

        btnExport.Enabled = True

    End Sub

    Private Sub txtSearch_KeyUp(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyUp
        Go = True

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

                Select Case SUM_Button
                    Case 1 'SUM

                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        GetHistory2_SUM()

                        Loading_Form.Close()

                    Case 2 'Per-Quad

                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        DataGridView1.DataSource = Nothing
                        DataGridView1.Rows.Clear()

                        GetHistory2()

                        Loading_Form.Close()

                End Select

                btnExport.Enabled = True

            Else
                MessageBox.Show("Invalid format. Expected 'Part number || Lot number'.")
            End If
        End If
    End Sub

    Private Sub btnSUM_Click(sender As Object, e As EventArgs) Handles btnSUM.Click
        SUM_Button = 1
        History2_SearchTriggger()

        If Go = True Then

            If Not String.IsNullOrEmpty(txtSearch.Text) Then
                Dim combined As String = txtSearch.Text
                Dim parts() As String = combined.Split(New String() {" || "}, StringSplitOptions.None)

                If parts.Length >= 2 Then
                    Dim partNumber As String = parts(0).Trim()
                    Dim lotNumber As String = parts(1).Trim()

                    ' Assign to your public variables
                    History_PartNum = partNumber
                    History_LotNum = lotNumber

                    'MessageBox.Show($"Part={partNumber}, Lot={lotNumber}")

                    Select Case SUM_Button
                        Case 1 'SUM

                            Loading_Form.Show()
                            Loading_Form.Refresh()

                            GetHistory2_SUM()

                            Loading_Form.Close()

                        Case 2 'Per-Quad

                            Loading_Form.Show()
                            Loading_Form.Refresh()

                            DataGridView1.DataSource = Nothing
                            DataGridView1.Rows.Clear()

                            GetHistory2()

                            Loading_Form.Close()

                    End Select

                Else
                    MessageBox.Show("Invalid format. Expected 'Part number || Lot number'.")
                End If
            Else

                Select Case SUM_Button
                    Case 1 'SUM

                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        Show_Data_ByDate_SUM()

                        Loading_Form.Close()

                    Case 2 'Per-Quad

                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        DataGridView1.DataSource = Nothing
                        DataGridView1.Rows.Clear()

                        Show_Data_ByDate()

                        Loading_Form.Close()

                End Select
            End If
        End If
    End Sub

    Private Sub btnPerQuad_Click(sender As Object, e As EventArgs) Handles btnPerQuad.Click
        SUM_Button = 2
        History2_SearchTriggger()

        If Go = True Then
            If Not String.IsNullOrEmpty(txtSearch.Text) Then
                Dim combined As String = txtSearch.Text
                Dim parts() As String = combined.Split(New String() {" || "}, StringSplitOptions.None)

                If parts.Length >= 2 Then
                    Dim partNumber As String = parts(0).Trim()
                    Dim lotNumber As String = parts(1).Trim()

                    ' Assign to your public variables
                    History_PartNum = partNumber
                    History_LotNum = lotNumber

                    'MessageBox.Show($"Part={partNumber}, Lot={lotNumber}")

                    Select Case SUM_Button
                        Case 1 'SUM

                            Loading_Form.Show()
                            Loading_Form.Refresh()

                            GetHistory2_SUM()

                            Loading_Form.Close()

                        Case 2 'Per-Quad

                            Loading_Form.Show()
                            Loading_Form.Refresh()

                            GetHistory2()

                            Loading_Form.Close()

                    End Select

                Else
                    MessageBox.Show("Invalid format. Expected 'Part number || Lot number'.")
                End If
            Else

                Select Case SUM_Button
                    Case 1 'SUM
                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        Show_Data_ByDate_SUM()

                        Loading_Form.Close()

                    Case 2 'Per-Quad
                        Loading_Form.Show()
                        Loading_Form.Refresh()

                        Show_Data_ByDate()

                        Loading_Form.Close()
                End Select
            End If
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Loading_Form.Show()
        Console.WriteLine(dtpStartTime.Value.TimeOfDay)
        Console.WriteLine(dtpEndTime.Value.TimeOfDay)
    End Sub

    Public ExportLocation As String

    Private Sub btmExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim year As String = Date.Now.ToString("MMM dd yyyy HH-mm")

        FolderBrowserDialog1.Description = "Select download location"
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            ExportLocation = FolderBrowserDialog1.SelectedPath.ToString


            ExportLocation &= "\" & year & " VI Data.xlsx"

            Thread.Sleep(500)

            ExportHistory(DataGridView1, ExportLocation)
            MessageBox.Show("Export complete! File saved at: " & ExportLocation)
        Else
            MessageBox.Show("Export canceled. No folder selected.")
        End If
    End Sub
End Class