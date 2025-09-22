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
            .DataGridView1.DataSource = Nothing
            .DataGridView1.Rows.Clear()
            .DataGridView2.DataSource = Nothing
            .DataGridView2.Rows.Clear()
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
                UpdateAll_Qty_Dicing()
                UpdateAll_Qty_FirstBE()

                Add_Data_toHistory()
                Update_History_From_Dicing_WithArray()
                Update_History_From_FirstBE_WithArray()

                ResetDicingQuads()
                ResetFirstBE_Quads()

                MsgBox("The data has been saved successfully.")

                ClearDetails()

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

End Module