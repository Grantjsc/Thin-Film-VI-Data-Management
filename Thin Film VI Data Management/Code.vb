Imports System.IO
Imports System.Net.Mail
Imports OfficeOpenXml
Imports OfficeOpenXml.Style
Module Function_Module

    '======================< Form1 Code >======================

    Sub ShowHistory()
        With History_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(History_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub ShowHistory2()
        With History_Form2
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(History_Form2)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub
    Sub ShowAddDeleteAssociateForm()
        With AddDelete_Associate_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(AddDelete_Associate_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub ShowAddDelete_RejectTypeForm()
        With AddDelete_RejectType_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(AddDelete_RejectType_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With

        Select Case RejectType_For_FormLoad
            Case 1 ' Dicing
                AddDelete_RejectType_Form.lblTitle.Text = "Add or Delete Dicing Reject Type"

            Case 2 ' First BE-VI
                AddDelete_RejectType_Form.lblTitle.Text = "Add or Delete First BE Reject Type"

        End Select
    End Sub

    Sub ShowAddDelete_PNForm()
        With AddDelete_PN_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(AddDelete_PN_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub ShowEditLot_Form()
        With EditLot_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(EditLot_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    '======================< Main_Form Code >======================

    Sub Show_MainForm()
        With Main_Form
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(Main_Form)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub Show_MainFormD2()
        With Main_FormD2
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(Main_FormD2)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub Show_MainFormD3()
        With Main_FormD3
            .TopLevel = False
            Form1.MasterPanel.Controls.Add(Main_FormD3)
            .WindowState = FormWindowState.Maximized
            .BringToFront()
            .Show()
        End With
    End Sub

    Sub ClearDetails()
        With Main_FormD2
            .txtPartNum.Clear()
            .txtLotNum.Clear()
            .txtName.Clear()
            .txtQtyInput.Clear()
            .txtTtlRejects.Clear()
            .txtTtlOutput.Clear()
            .txtYield.Clear()
            .lblDicingRej.Text = ""
            .lblFirstBE.Text = ""
            .DataGridView1.DataSource = Nothing
            .DataGridView1.Rows.Clear()
            .DataGridView2.DataSource = Nothing
            .DataGridView2.Rows.Clear()

            .txtRemarks.Clear()
            .txtPartNum.Focus()
            .btnSave.Enabled = False
        End With
    End Sub

    '=====<  Getting the Total SUM base on DataGridView >=====
    Sub ComputeRejectTotalsFromGrid()
        ' Reset totals
        DicingRejectTotal = 0
        FirstBERejectTotal = 0
        OverallTotalReject = 0

        ' --- sum DataGridView1 (Dicing) ---
        For Each row As DataGridViewRow In Main_FormD2.DataGridView1.Rows
            If Not row.IsNewRow Then
                DicingRejectTotal += CInt(row.Cells("Quad_1").Value) +
                                     CInt(row.Cells("Quad_2").Value) +
                                     CInt(row.Cells("Quad_3").Value) +
                                     CInt(row.Cells("Quad_4").Value) +
                                     CInt(row.Cells("Quad_5").Value) +
                                     CInt(row.Cells("Quad_6").Value)
            End If
        Next

        ' --- sum DataGridView2 (FirstBE) ---
        For Each row As DataGridViewRow In Main_FormD2.DataGridView2.Rows
            If Not row.IsNewRow Then
                FirstBERejectTotal += CInt(row.Cells("Quad_1").Value) +
                                      CInt(row.Cells("Quad_2").Value) +
                                      CInt(row.Cells("Quad_3").Value) +
                                      CInt(row.Cells("Quad_4").Value) +
                                      CInt(row.Cells("Quad_5").Value) +
                                      CInt(row.Cells("Quad_6").Value)
            End If
        Next

        Main_FormD2.lblDicingRej.Text = DicingRejectTotal.ToString("N0")
        Main_FormD2.lblFirstBE.Text = FirstBERejectTotal.ToString("N0")

        ' --- overall total ---
        OverallTotalReject = DicingRejectTotal + FirstBERejectTotal

        ' --- update textboxes on Main_FormD2 ---
        Main_FormD2.txtTtlRejects.Text = OverallTotalReject.ToString("N0")

        ' Compute total output = input - rejects
        Dim inputQty As Integer = 0
        If Integer.TryParse(CInt(Main_FormD2.txtQtyInput.Text), inputQty) Then

            LotOutput = (inputQty - OverallTotalReject)
            Main_FormD2.txtTtlOutput.Text = LotOutput.ToString("N0")

            LotYield = LotOutput / CInt(Main_FormD2.txtQtyInput.Text)
            LotYield = Math.Round(LotYield * 100, 2)

            Main_FormD2.txtYield.Text = LotYield.ToString & "%"

        Else
            Main_FormD2.txtTtlOutput.Text = "0"
        End If
    End Sub

    '====< Saving the data for History >=====
    Sub SaveData()
        If String.IsNullOrEmpty(Main_FormD2.txtPartNum.Text) Then
            MsgBox("Please enter the part number!", MsgBoxStyle.Critical)
            Main_FormD2.txtPartNum.Focus()

        ElseIf String.IsNullOrEmpty(Main_FormD2.txtLotNum.Text) Then
            MsgBox("Please enter the lot number!", MsgBoxStyle.Critical)
            Main_FormD2.txtLotNum.Focus()

        ElseIf String.IsNullOrEmpty(Main_FormD2.txtName.Text) Then
            MsgBox("Please enter your name!", MsgBoxStyle.Critical)
            Main_FormD2.txtName.Focus()

        Else

            Dim result As DialogResult
            result = MessageBox.Show("Do you want to save this data?", "Save Data",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                'UpdateAll_Qty_Dicing()
                'UpdateAll_Qty_FirstBE()

                'MoveDicingDataToMaster()
                'MoveFirstBE_DataToMaster()

                'ResetDicingQuads()
                'ResetFirstBE_Quads()

                'MsgBox("The data has been saved successfully.")

                'ClearDetails()


                '***<REQUIRED FLOW>***

                Saving_Form.Show()
                Saving_Form.Refresh()

                UpdateAll_Qty_Dicing()
                UpdateAll_Qty_FirstBE()

                Add_Data_toHistory()
                Update_History_From_Dicing_WithArray()
                Update_History_From_FirstBE_WithArray()

                ResetDicingQuads()
                ResetFirstBE_Quads()

                MsgBox("The data has been saved successfully.")

                ClearDetails()

                Saving_Form.Close()
            End If

        End If

    End Sub


    '======================< History_Form2 Code >======================

    Sub History2_SearchTriggger()

        Select Case SUM_Button
            Case 1 'SUM

                History_Form2.btnSUM.ForeColor = Color.White
                History_Form2.btnSUM.FillColor = SystemColors.ActiveCaption

                History_Form2.btnPerQuad.ForeColor = Color.Black
                History_Form2.btnPerQuad.FillColor = Color.Transparent


            Case 2 'Per-Quad


                History_Form2.btnSUM.ForeColor = Color.Black
                History_Form2.btnSUM.FillColor = Color.Transparent

                History_Form2.btnPerQuad.ForeColor = Color.White
                History_Form2.btnPerQuad.FillColor = SystemColors.ActiveCaption

        End Select

    End Sub

    Public HistoryColumns As String()

    Public Sub ExportHistory(dgv As DataGridView, filePath As String)

        OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial

        Using package As New ExcelPackage()
            Dim ws = package.Workbook.Worksheets.Add("VI Rejects")

            '--- your HistoryColumns list ---
            Select Case SUM_Button
                Case 1 'SUM
                    HistoryColumns = {
                                        "Lot_Num",
                                        "Part_Num",
                                        "Good",
                                        "Reject",
                                        "Total",
                                        "Yield",
                                        "Remarks",
                                        "Buy_off_Sampkes_Before_Tin_Dip",
                                        "Cross_Section_Sample",
                                        "In_Process",
                                        "Chipping",
                                        "Damaged_Body",
                                        "Deep_Cut",
                                        "Dicing_Burrs",
                                        "Dicing_Fly_Off",
                                        "Floor_Scrap",
                                        "Hole_on_Cavity",
                                        "Offset_Cut",
                                        "Scratch_on_Body",
                                        "Scratch_on_Terminal",
                                        "Shallow_Cut",
                                        "Slant_Cut",
                                        "Thin_Side",
                                        "Unbalanced_Terminal",
                                        "Castellation_Seep",
                                        "Chemical_Seep",
                                        "Contamination_on_Body_and_Marking",
                                        "Contamination_on_Epoxy",
                                        "Contamination_on_Terminal",
                                        "Delamination",
                                        "Epoxy_Burrs",
                                        "Excess_Plating",
                                        "Icicles",
                                        "No_Wire",
                                        "Off_Centered_Terminal",
                                        "Offset_Layer",
                                        "Offset_Wire",
                                        "Plating_Peel_Off",
                                        "Plating_Voids",
                                        "Poor_Marking",
                                        "Poor_Plating",
                                        "Rough_Plating",
                                        "Squeeze_Out",
                                        "Twin_Fuse",
                                        "Under_Etched",
                                        "Wire_Burrs",
                                        "Others",
                                        "DateTime",
                                        "AssociateName"
                                    }
                Case 2 'Per-Quad
                    HistoryColumns = {
                                        "Lot_Num",
                                        "Part_Num",
                                        "Quad_Num",
                                        "Good",
                                        "Reject",
                                        "Total",
                                        "Yield",
                                        "Remarks",
                                        "Buy_off_Sampkes_Before_Tin_Dip",
                                        "Cross_Section_Sample",
                                        "In_Process",
                                        "Chipping",
                                        "Damaged_Body",
                                        "Deep_Cut",
                                        "Dicing_Burrs",
                                        "Dicing_Fly_Off",
                                        "Floor_Scrap",
                                        "Hole_on_Cavity",
                                        "Offset_Cut",
                                        "Scratch_on_Body",
                                        "Scratch_on_Terminal",
                                        "Shallow_Cut",
                                        "Slant_Cut",
                                        "Thin_Side",
                                        "Unbalanced_Terminal",
                                        "Castellation_Seep",
                                        "Chemical_Seep",
                                        "Contamination_on_Body_and_Marking",
                                        "Contamination_on_Epoxy",
                                        "Contamination_on_Terminal",
                                        "Delamination",
                                        "Epoxy_Burrs",
                                        "Excess_Plating",
                                        "Icicles",
                                        "No_Wire",
                                        "Off_Centered_Terminal",
                                        "Offset_Layer",
                                        "Offset_Wire",
                                        "Plating_Peel_Off",
                                        "Plating_Voids",
                                        "Poor_Marking",
                                        "Poor_Plating",
                                        "Rough_Plating",
                                        "Squeeze_Out",
                                        "Twin_Fuse",
                                        "Under_Etched",
                                        "Wire_Burrs",
                                        "Others",
                                        "DateTime",
                                        "AssociateName"
                                    }
            End Select



            '--- Step 2: Write column headers (Row 2) ---
            Dim colIndex As Integer = 1
            For Each colName In HistoryColumns
                If dgv.Columns.Contains(colName) Then
                    ws.Cells(2, colIndex).Value = dgv.Columns(colName).HeaderText
                    ws.Cells(2, colIndex).Style.Font.Bold = True
                    ws.Cells(2, colIndex).Style.Fill.PatternType = ExcelFillStyle.Solid
                    ws.Cells(2, colIndex).Style.Fill.BackgroundColor.SetColor(Color.LightGray)
                    colIndex += 1
                End If
            Next

            '--- Step 2a: Write sub-headers (Row 1) ---
            ' find start/end indices for the grouped columns
            Dim dicingStart As Integer = Array.IndexOf(HistoryColumns, "Buy_off_Sampkes_Before_Tin_Dip") + 1
            Dim dicingEnd As Integer = Array.IndexOf(HistoryColumns, "Unbalanced_Terminal") + 1
            Dim firstbeviStart As Integer = Array.IndexOf(HistoryColumns, "Castellation_Seep") + 1
            Dim firstbeviEnd As Integer = Array.IndexOf(HistoryColumns, "Others") + 1

            ' only draw if indices valid
            If dicingStart > 0 AndAlso dicingEnd >= dicingStart Then
                ws.Cells(1, dicingStart, 1, dicingEnd).Merge = True
                ws.Cells(1, dicingStart).Value = "Dicing Rejects"
                ws.Cells(1, dicingStart).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                ws.Cells(1, dicingStart).Style.Font.Bold = True
                ws.Cells(1, dicingStart).Style.Fill.PatternType = ExcelFillStyle.Solid
                ws.Cells(1, dicingStart).Style.Fill.BackgroundColor.SetColor(Color.LightBlue)
            End If

            If firstbeviStart > 0 AndAlso firstbeviEnd >= firstbeviStart Then
                ws.Cells(1, firstbeviStart, 1, firstbeviEnd).Merge = True
                ws.Cells(1, firstbeviStart).Value = "Before SBE VI REJECTS"
                ws.Cells(1, firstbeviStart).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                ws.Cells(1, firstbeviStart).Style.Font.Bold = True
                ws.Cells(1, firstbeviStart).Style.Fill.PatternType = ExcelFillStyle.Solid
                ws.Cells(1, firstbeviStart).Style.Fill.BackgroundColor.SetColor(Color.LightGreen)
            End If

            '--- Step 3: Write data rows (start at row 3) ---
            Dim rowIndex As Integer = 3
            For Each row As DataGridViewRow In dgv.Rows
                If Not row.IsNewRow Then
                    colIndex = 1
                    For Each colName In HistoryColumns
                        If dgv.Columns.Contains(colName) Then
                            Dim cellValue = row.Cells(colName).Value

                            ' DateTime formatting
                            If colName.ToLower().Contains("datetime") AndAlso cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                                Dim dt As DateTime
                                If TypeOf cellValue Is DateTime Then
                                    dt = CType(cellValue, DateTime)
                                ElseIf IsNumeric(cellValue) Then
                                    dt = DateTime.FromOADate(Convert.ToDouble(cellValue))
                                Else
                                    DateTime.TryParse(cellValue.ToString(), dt)
                                End If
                                ws.Cells(rowIndex, colIndex).Value = dt
                                ws.Cells(rowIndex, colIndex).Style.Numberformat.Format = "MM/dd/yyyy hh:mm AM/PM"
                            Else
                                ws.Cells(rowIndex, colIndex).Value = cellValue
                            End If
                            colIndex += 1
                        End If
                    Next
                    rowIndex += 1
                End If
            Next

            ws.Cells(ws.Dimension.Address).AutoFitColumns()

            Dim fileInfo As New FileInfo(filePath)
            package.SaveAs(fileInfo)
        End Using
    End Sub

End Module