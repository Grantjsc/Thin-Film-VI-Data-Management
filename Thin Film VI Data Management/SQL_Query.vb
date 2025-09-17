Imports System.Data.SqlClient

Module Query_Module
    '========================< FOR GENERAL USE >==========================
    Public connString As String = "Data Source=BTMESSQLDEV03;Initial Catalog=LFPH_ThinFilm;Persist Security Info=True;User ID=mesph;Password=PHFuse;TrustServerCertificate=True"
    Public Dbconnection As New SqlConnection(connString)

    Sub ConOpen()
        If Dbconnection.State = ConnectionState.Closed Then
            Dbconnection.Open()
        End If
    End Sub
    Sub ConClose()
        If Dbconnection.State = ConnectionState.Open Then
            Dbconnection.Close()
        End If
    End Sub

    '========================< FOR Main_FormD2 >==========================
    Sub MainFormD2_Table1_Design()
        With Main_FormD2

            ' Rename column headers
            .DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("Dicing_Rej_Type").HeaderText = "Reject Type"
            .DataGridView1.Columns("Dicing_Rej_Type").ReadOnly = True
            .DataGridView1.Columns("Quad_1").HeaderText = "Quad 1"
            .DataGridView1.Columns("Quad_2").HeaderText = "Quad 2"
            .DataGridView1.Columns("Quad_3").HeaderText = "Quad 3"
            .DataGridView1.Columns("Quad_4").HeaderText = "Quad 4"
            .DataGridView1.Columns("Quad_5").HeaderText = "Quad 5"
            .DataGridView1.Columns("Quad_6").HeaderText = "Quad 6"

            .DataGridView1.Columns("Dicing_Rej_Type").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            .DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.Font = New Font(Main_FormD2.DataGridView2.Font, FontStyle.Bold)
            .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In Main_FormD2.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub MainFormD2_Table2_Design()
        With Main_FormD2

            ' Rename column headers
            .DataGridView2.Columns("ID").Visible = False
            .DataGridView2.Columns("FirstBE_Rej_Type").HeaderText = "Reject Type"
            .DataGridView2.Columns("FirstBE_Rej_Type").ReadOnly = True
            .DataGridView2.Columns("Quad_1").HeaderText = "Quad 1"
            .DataGridView2.Columns("Quad_2").HeaderText = "Quad 2"
            .DataGridView2.Columns("Quad_3").HeaderText = "Quad 3"
            .DataGridView2.Columns("Quad_4").HeaderText = "Quad 4"
            .DataGridView2.Columns("Quad_5").HeaderText = "Quad 5"
            .DataGridView2.Columns("Quad_6").HeaderText = "Quad 6"

            .DataGridView2.Columns("FirstBE_Rej_Type").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            .DataGridView2.Columns("FirstBE_Rej_Type").DefaultCellStyle.Font = New Font(Main_FormD2.DataGridView2.Font, FontStyle.Bold)
            .DataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView2.Columns("FirstBE_Rej_Type").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView2.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView2.EnableHeadersVisualStyles = False
            .DataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In Main_FormD2.DataGridView2.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub Load_Table1()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT ID, Dicing_Rej_Type, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6 
                      FROM VI_DataManagement_DicingRej_tb"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Main_FormD2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Main_FormD2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            MainFormD2_Table1_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Load_Table2()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT ID, FirstBE_Rej_Type, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6 
                      FROM VI_DataManagement_FirstBE_Rej_tb "

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            Main_FormD2.DataGridView2.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In Main_FormD2.DataGridView2.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            MainFormD2_Table2_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Get_AssociateName_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT FullName FROM VI_DataManagement_Associate_tb ORDER BY FullName ASC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("FullName").ToString()
                column.Add(fullName)

            Next

            Main_FormD2.txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
            Main_FormD2.txtName.AutoCompleteCustomSource = column
            Main_FormD2.txtName.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub


    '====< Saving the data for History >=====

    Sub UpdateAll_Qty_Dicing()
        ConOpen()
        Dim transaction As SqlTransaction = Dbconnection.BeginTransaction()

        Try
            For Each row As DataGridViewRow In Main_FormD2.DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim dicing As String = row.Cells("Dicing_Rej_Type").Value.ToString()
                    Dim Q1 As String = row.Cells("Quad_1").Value.ToString()
                    Dim Q2 As String = row.Cells("Quad_2").Value.ToString()
                    Dim Q3 As String = row.Cells("Quad_3").Value.ToString()
                    Dim Q4 As String = row.Cells("Quad_4").Value.ToString()
                    Dim Q5 As String = row.Cells("Quad_5").Value.ToString()
                    Dim Q6 As String = row.Cells("Quad_6").Value.ToString()

                    Dim query As String = "UPDATE VI_DataManagement_DicingRej_tb 
                                            SET Quad_1 = @qd_1, Quad_2 = @qd_2, Quad_3 = @qd_3, 
                                            Quad_4 = @qd_4, Quad_5 = @qd_5, Quad_6 = @qd_6  
                                            WHERE Dicing_Rej_Type = @dicingRej"

                    Using command As New SqlCommand(query, Dbconnection, transaction)
                        command.Parameters.AddWithValue("@qd_1", Q1)
                        command.Parameters.AddWithValue("@qd_2", Q2)
                        command.Parameters.AddWithValue("@qd_3", Q3)
                        command.Parameters.AddWithValue("@qd_4", Q4)
                        command.Parameters.AddWithValue("@qd_5", Q5)
                        command.Parameters.AddWithValue("@qd_6", Q6)
                        command.Parameters.AddWithValue("@dicingRej", dicing)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next

            transaction.Commit()
            'MsgBox("Data is saved", MsgBoxStyle.Information)

        Catch ex As Exception
            transaction.Rollback()
            MsgBox($"Error updating Dicing Reject: {ex.Message}")
        Finally
            ConClose()
        End Try
    End Sub

    Sub UpdateAll_Qty_FirstBE()
        ConOpen()
        Dim transaction As SqlTransaction = Dbconnection.BeginTransaction()

        Try
            For Each row As DataGridViewRow In Main_FormD2.DataGridView2.Rows
                If Not row.IsNewRow Then
                    Dim dicing As String = row.Cells("FirstBE_Rej_Type").Value.ToString()
                    Dim Q1 As String = row.Cells("Quad_1").Value.ToString()
                    Dim Q2 As String = row.Cells("Quad_2").Value.ToString()
                    Dim Q3 As String = row.Cells("Quad_3").Value.ToString()
                    Dim Q4 As String = row.Cells("Quad_4").Value.ToString()
                    Dim Q5 As String = row.Cells("Quad_5").Value.ToString()
                    Dim Q6 As String = row.Cells("Quad_6").Value.ToString()

                    Dim query As String = "UPDATE VI_DataManagement_FirstBE_Rej_tb 
                                            SET Quad_1 = @qd_1, Quad_2 = @qd_2, Quad_3 = @qd_3, 
                                            Quad_4 = @qd_4, Quad_5 = @qd_5, Quad_6 = @qd_6  
                                            WHERE FirstBE_Rej_Type = @dicingRej"

                    Using command As New SqlCommand(query, Dbconnection, transaction)
                        command.Parameters.AddWithValue("@qd_1", Q1)
                        command.Parameters.AddWithValue("@qd_2", Q2)
                        command.Parameters.AddWithValue("@qd_3", Q3)
                        command.Parameters.AddWithValue("@qd_4", Q4)
                        command.Parameters.AddWithValue("@qd_5", Q5)
                        command.Parameters.AddWithValue("@qd_6", Q6)
                        command.Parameters.AddWithValue("@dicingRej", dicing)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next

            transaction.Commit()

        Catch ex As Exception
            transaction.Rollback()
            MsgBox($"Error updating First BE-VI Reject: {ex.Message}")
        Finally
            ConClose()
        End Try
    End Sub

    Public Sub MoveDicingDataToMaster()

        Dim ProcessName As String = "Dicing Rejects"
        Dim Input As Integer = CInt(Main_FormD2.txtQtyInput.Text)

        ' Build select query to get source data
        Dim selectSql As String =
        "SELECT Dicing_Rej_Type, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6 " &
        "FROM VI_DataManagement_DicingRej_tb"

        ' Build insert query for destination
        Dim insertSql As String =
        "INSERT INTO VI_DataManagement_Master_tb " &
        "(DateTime, AssociateName, Lot_Num, Part_Num, Process, 
        RejectType, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6, 
        QtyInput, TotalOutput, DicingReject, FirstBEReject, TotalReject, Yield) " &
        "VALUES (@DateTime, @AssociateName, @Lot_Num, @Part_Num, @Process, 
                 @RejectType, @Quad_1, @Quad_2, @Quad_3, @Quad_4, @Quad_5, @Quad_6, 
                 @QtyIn, @TotalOut, @DicingRej, @FirstBeRej, @TotalRej, @Yield)"

        Try
            ConOpen()

            ' Step 1: Read all source rows
            Dim dt As New DataTable()
            Using da As New SqlDataAdapter(selectSql, Dbconnection)
                da.Fill(dt)
            End Using

            ' Step 2: Insert each row into Master table
            For Each row As DataRow In dt.Rows
                Using cmd As New SqlCommand(insertSql, Dbconnection)
                    cmd.Parameters.AddWithValue("@RejectType", row("Dicing_Rej_Type"))
                    cmd.Parameters.AddWithValue("@Quad_1", row("Quad_1"))
                    cmd.Parameters.AddWithValue("@Quad_2", row("Quad_2"))
                    cmd.Parameters.AddWithValue("@Quad_3", row("Quad_3"))
                    cmd.Parameters.AddWithValue("@Quad_4", row("Quad_4"))
                    cmd.Parameters.AddWithValue("@Quad_5", row("Quad_5"))
                    cmd.Parameters.AddWithValue("@Quad_6", row("Quad_6"))

                    ' DateTime formatted as MM/dd/yyyy hh:mm tt
                    cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"))

                    ' Extra fields from Main_Form2
                    cmd.Parameters.AddWithValue("@AssociateName", Main_FormD2.txtName.Text)
                    cmd.Parameters.AddWithValue("@Lot_Num", Main_FormD2.txtLotNum.Text)
                    cmd.Parameters.AddWithValue("@Part_Num", Main_FormD2.txtPartNum.Text)
                    cmd.Parameters.AddWithValue("@Process", ProcessName)
                    cmd.Parameters.AddWithValue("@QtyIn", Input)
                    cmd.Parameters.AddWithValue("@TotalOut", LotOutput)
                    cmd.Parameters.AddWithValue("@DicingRej", DicingRejectTotal)
                    cmd.Parameters.AddWithValue("@FirstBeRej", FirstBERejectTotal)
                    cmd.Parameters.AddWithValue("@TotalRej", OverallTotalReject)
                    cmd.Parameters.AddWithValue("@Yield", LotYield)

                    cmd.ExecuteNonQuery()
                End Using
            Next

            Console.WriteLine("Data moved successfully.")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ConClose()
        End Try
    End Sub

    Public Sub MoveFirstBE_DataToMaster()

        Dim ProcessName As String = "First BE - VI Rejects"
        Dim Input As Integer = CInt(Main_FormD2.txtQtyInput.Text)

        ' Build select query to get source data
        Dim selectSql As String =
        "SELECT FirstBE_Rej_Type, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6 " &
        "FROM VI_DataManagement_FirstBE_Rej_tb"

        ' Build insert query for destination
        Dim insertSql As String =
        "INSERT INTO VI_DataManagement_Master_tb " &
        "(DateTime, AssociateName, Lot_Num, Part_Num, Process, 
        RejectType, Quad_1, Quad_2, Quad_3, Quad_4, Quad_5, Quad_6, 
       QtyInput, TotalOutput, DicingReject, FirstBEReject, TotalReject, Yield) " &
        "VALUES (@DateTime, @AssociateName, @Lot_Num, @Part_Num, @Process, 
                 @RejectType, @Quad_1, @Quad_2, @Quad_3, @Quad_4, @Quad_5, @Quad_6, 
                 @QtyIn, @TotalOut, @DicingRej, @FirstBeRej, @TotalRej, @Yield)"

        Try
            ConOpen()

            ' Step 1: Read all source rows
            Dim dt As New DataTable()
            Using da As New SqlDataAdapter(selectSql, Dbconnection)
                da.Fill(dt)
            End Using

            ' Step 2: Insert each row into Master table
            For Each row As DataRow In dt.Rows
                Using cmd As New SqlCommand(insertSql, Dbconnection)
                    cmd.Parameters.AddWithValue("@RejectType", row("FirstBE_Rej_Type"))
                    cmd.Parameters.AddWithValue("@Quad_1", row("Quad_1"))
                    cmd.Parameters.AddWithValue("@Quad_2", row("Quad_2"))
                    cmd.Parameters.AddWithValue("@Quad_3", row("Quad_3"))
                    cmd.Parameters.AddWithValue("@Quad_4", row("Quad_4"))
                    cmd.Parameters.AddWithValue("@Quad_5", row("Quad_5"))
                    cmd.Parameters.AddWithValue("@Quad_6", row("Quad_6"))

                    ' DateTime formatted as MM/dd/yyyy hh:mm tt
                    cmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"))

                    ' Extra fields from Main_Form2
                    cmd.Parameters.AddWithValue("@AssociateName", Main_FormD2.txtName.Text)
                    cmd.Parameters.AddWithValue("@Lot_Num", Main_FormD2.txtLotNum.Text)
                    cmd.Parameters.AddWithValue("@Part_Num", Main_FormD2.txtPartNum.Text)
                    cmd.Parameters.AddWithValue("@Process", ProcessName)
                    cmd.Parameters.AddWithValue("@QtyIn", Input)
                    cmd.Parameters.AddWithValue("@TotalOut", LotOutput)
                    cmd.Parameters.AddWithValue("@DicingRej", DicingRejectTotal)
                    cmd.Parameters.AddWithValue("@FirstBeRej", FirstBERejectTotal)
                    cmd.Parameters.AddWithValue("@TotalRej", OverallTotalReject)
                    cmd.Parameters.AddWithValue("@Yield", LotYield)

                    cmd.ExecuteNonQuery()
                End Using
            Next

            Console.WriteLine("Data moved successfully.")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ConClose()
        End Try
    End Sub

    Public Sub ResetDicingQuads()
        Dim sql As String =
        "UPDATE VI_DataManagement_DicingRej_tb " &
        "SET Quad_1=0, Quad_2=0, Quad_3=0, Quad_4=0, Quad_5=0, Quad_6=0"

        Try
            ConOpen()
            Using cmd As New SqlCommand(sql, Dbconnection)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                'MessageBox.Show(rowsAffected.ToString() & " rows updated to 0.")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ConClose()
        End Try
    End Sub

    Public Sub ResetFirstBE_Quads()
        Dim sql As String =
        "UPDATE VI_DataManagement_FirstBE_Rej_tb " &
        "SET Quad_1=0, Quad_2=0, Quad_3=0, Quad_4=0, Quad_5=0, Quad_6=0"

        Try
            ConOpen()
            Using cmd As New SqlCommand(sql, Dbconnection)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                'MessageBox.Show(rowsAffected.ToString() & " rows updated to 0.")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ConClose()
        End Try
    End Sub

    '====< Getting the Total SUM of Dicing Reject >=====

    'Public Sub GetQuadSums()
    '    Dim sql As String =
    '    "SELECT " &
    '    "ISNULL(SUM(Quad_1),0) AS Sum_Quad1, " &
    '    "ISNULL(SUM(Quad_2),0) AS Sum_Quad2, " &
    '    "ISNULL(SUM(Quad_3),0) AS Sum_Quad3, " &
    '    "ISNULL(SUM(Quad_4),0) AS Sum_Quad4, " &
    '    "ISNULL(SUM(Quad_5),0) AS Sum_Quad5, " &
    '    "ISNULL(SUM(Quad_6),0) AS Sum_Quad6, " &
    '    "ISNULL(SUM(Quad_1 + Quad_2 + Quad_3 + Quad_4 + Quad_5 + Quad_6),0) AS TotalSum " &
    '    "FROM VI_DataManagement_DicingRej_tb"

    '    Using cmd As New SqlCommand(sql, Dbconnection)
    '        ConOpen()
    '        Using reader As SqlDataReader = cmd.ExecuteReader()
    '            If reader.Read() Then
    '                Dim sum1 As Integer = reader("Sum_Quad1")
    '                Dim sum2 As Integer = reader("Sum_Quad2")
    '                Dim sum3 As Integer = reader("Sum_Quad3")
    '                Dim sum4 As Integer = reader("Sum_Quad4")
    '                Dim sum5 As Integer = reader("Sum_Quad5")
    '                Dim sum6 As Integer = reader("Sum_Quad6")
    '                Dim total As Integer = reader("TotalSum")

    '                MessageBox.Show($"Q1={sum1}, Q2={sum2}, Q3={sum3}, Q4={sum4}, Q5={sum5}, Q6={sum6}, Total={total}")
    '            End If
    '        End Using
    '        ConClose()
    '    End Using
    'End Sub

    Public DicingRejectTotal As Integer
    Public FirstBERejectTotal As Integer
    Public OverallTotalReject As Integer
    Public LotOutput As Integer
    Public LotYield As Decimal

    Public Sub LoadRejectTotals()
        DicingRejectTotal = 0
        FirstBERejectTotal = 0
        OverallTotalReject = 0

        Dim sql As String = "SELECT TableName, " &
                            "SUM(Quad_1 + Quad_2 + Quad_3 + Quad_4 + Quad_5 + Quad_6) AS TotalSum " &
                            "FROM (" &
                            " SELECT 'VI_DataManagement_DicingRej_tb' AS TableName, Quad_1,Quad_2,Quad_3,Quad_4,Quad_5,Quad_6 FROM VI_DataManagement_DicingRej_tb " &
                            " UNION ALL " &
                            " SELECT 'VI_DataManagement_FirstBE_Rej_tb' AS TableName, Quad_1,Quad_2,Quad_3,Quad_4,Quad_5,Quad_6 FROM VI_DataManagement_FirstBE_Rej_tb " &
                            ") AS Combined " &
                            "GROUP BY TableName"

        Using cmd As New SqlCommand(sql, Dbconnection)
            ConOpen()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim tbl As String = reader("TableName").ToString()
                    Dim total As Integer = reader.GetInt32(reader.GetOrdinal("TotalSum"))

                    If tbl = "VI_DataManagement_DicingRej_tb" Then
                        DicingRejectTotal = total
                    ElseIf tbl = "VI_DataManagement_FirstBE_Rej_tb" Then
                        FirstBERejectTotal = total
                    End If
                End While
            End Using
            ConClose()
        End Using

        OverallTotalReject = DicingRejectTotal + FirstBERejectTotal

        Main_FormD2.txtTtlRejects.Text = OverallTotalReject

        Main_FormD2.txtTtlOutput.Text = CInt(Main_FormD2.txtQtyInput.Text) - OverallTotalReject

        ' Optional: show values
        ' MessageBox.Show($"Dicing={DicingRejectTotal}, FirstBE={FirstBERejectTotal}, Overall={OverallTotalReject}")
    End Sub

    '========================< FOR History_Form >==========================

    Public History_PartNum As String
    Public History_LotNum As String

    Sub Get_PartnumberCombi_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Part_Num, Lot_Num FROM VI_DataManagement_Master_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Part_Num").ToString() & " || " & Data.Tables(0).Rows(i)("Lot_Num").ToString()
                column.Add(fullName)

            Next

            History_Form.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            History_Form.txtSearch.AutoCompleteCustomSource = column
            History_Form.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub GetHistory()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter

            MyData = "SELECT * From VI_DataManagement_Master_tb WHERE Part_Num = @partnumber AND Lot_Num = @lotnumber"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            cmd.Parameters.AddWithValue("@partnumber", History_PartNum)
            cmd.Parameters.AddWithValue("@lotnumber", History_LotNum)

            adap.Fill(Data)

            If Data.Rows.Count > 0 Then

                Dim row As DataRow = Data.Rows(0)

                History_Form.txtName.Text = Data.Rows(0).Item("AssociateName").ToString
                History_Form.txtLotNum.Text = Data.Rows(0).Item("Lot_Num").ToString
                History_Form.txtPartNum.Text = Data.Rows(0).Item("Part_Num").ToString

                ' Numeric fields – convert first, then format
                History_Form.txtQtyInput.Text =
                FormatNumber(If(IsDBNull(Row("QtyInput")), 0D, Convert.ToDecimal(Row("QtyInput"))), 0)

                History_Form.txtTtlOutput.Text =
                FormatNumber(If(IsDBNull(Row("TotalOutput")), 0D, Convert.ToDecimal(Row("TotalOutput"))), 0)

                History_Form.txtDicingRej.Text =
                FormatNumber(If(IsDBNull(Row("DicingReject")), 0D, Convert.ToDecimal(Row("DicingReject"))), 0)

                History_Form.txtFirstBeRej.Text =
                FormatNumber(If(IsDBNull(Row("FirstBEReject")), 0D, Convert.ToDecimal(Row("FirstBEReject"))), 0)

                History_Form.txtTtlRejects.Text =
                FormatNumber(If(IsDBNull(row("TotalReject")), 0D, Convert.ToDecimal(row("TotalReject"))), 0)

                History_Form.txtYield.Text = Data.Rows(0).Item("Yield").ToString & "%"

                Load_DicingTableHistory()
                Load_FirstBE_TableHistory()

            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub History_DicingTable_Design()
        With History_Form

            ' Rename column headers
            .DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("Part_Num").Visible = False
            .DataGridView1.Columns("Lot_Num").Visible = False
            .DataGridView1.Columns("Process").Visible = False
            .DataGridView1.Columns("RejectType").HeaderText = "Reject Type"
            .DataGridView1.Columns("Quad_1").HeaderText = "Quad 1"
            .DataGridView1.Columns("Quad_2").HeaderText = "Quad 2"
            .DataGridView1.Columns("Quad_3").HeaderText = "Quad 3"
            .DataGridView1.Columns("Quad_4").HeaderText = "Quad 4"
            .DataGridView1.Columns("Quad_5").HeaderText = "Quad 5"
            .DataGridView1.Columns("Quad_6").HeaderText = "Quad 6"

            .DataGridView1.Columns("RejectType").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            .DataGridView1.Columns("RejectType").DefaultCellStyle.Font = New Font(History_Form.DataGridView2.Font, FontStyle.Bold)
            .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView1.Columns("RejectType").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In History_Form.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub History_FirsBE_Table_Design()
        With History_Form

            ' Rename column headers
            .DataGridView2.Columns("ID").Visible = False
            .DataGridView2.Columns("Part_Num").Visible = False
            .DataGridView2.Columns("Lot_Num").Visible = False
            .DataGridView2.Columns("Process").Visible = False
            .DataGridView2.Columns("RejectType").HeaderText = "Reject Type"
            .DataGridView2.Columns("Quad_1").HeaderText = "Quad 1"
            .DataGridView2.Columns("Quad_2").HeaderText = "Quad 2"
            .DataGridView2.Columns("Quad_3").HeaderText = "Quad 3"
            .DataGridView2.Columns("Quad_4").HeaderText = "Quad 4"
            .DataGridView2.Columns("Quad_5").HeaderText = "Quad 5"
            .DataGridView2.Columns("Quad_6").HeaderText = "Quad 6"

            .DataGridView2.Columns("RejectType").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            .DataGridView2.Columns("RejectType").DefaultCellStyle.Font = New Font(History_Form.DataGridView2.Font, FontStyle.Bold)
            .DataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView2.Columns("RejectType").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView2.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView2.EnableHeadersVisualStyles = False
            .DataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In History_Form.DataGridView2.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub Load_DicingTableHistory()

        Dim Process As String = "Dicing Rejects"
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        'FORMAT(Qty, 'N0')
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT ID, Part_Num, Lot_Num, Process, RejectType, 
                                   FORMAT(Quad_1, 'N0') AS Quad_1, FORMAT(Quad_2, 'N0') AS Quad_2, 
                                   FORMAT(Quad_3, 'N0') AS Quad_3, FORMAT(Quad_4, 'N0')  AS Quad_4, 
                                   FORMAT(Quad_5, 'N0') AS Quad_5, FORMAT(Quad_6, 'N0') AS Quad_6 
                                   FROM VI_DataManagement_Master_tb WHERE Part_Num = @partnumber AND Lot_Num = @lotnumber AND 
                                   Process = @ProcessName"

            command.Parameters.AddWithValue("@partnumber", History_PartNum)
            command.Parameters.AddWithValue("@lotnumber", History_LotNum)
            command.Parameters.AddWithValue("@ProcessName", Process)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            History_DicingTable_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Load_FirstBE_TableHistory()

        Dim Process As String = "First BE - VI Rejects"
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT ID, Part_Num, Lot_Num, Process, RejectType, 
                                   FORMAT(Quad_1, 'N0') AS Quad_1, FORMAT(Quad_2, 'N0') AS Quad_2, 
                                   FORMAT(Quad_3, 'N0') AS Quad_3, FORMAT(Quad_4, 'N0')  AS Quad_4, 
                                   FORMAT(Quad_5, 'N0') AS Quad_5, FORMAT(Quad_6, 'N0') AS Quad_6 
                                   FROM VI_DataManagement_Master_tb WHERE Part_Num = @partnumber AND Lot_Num = @lotnumber AND 
                                   Process = @ProcessName"

            command.Parameters.AddWithValue("@partnumber", History_PartNum)
            command.Parameters.AddWithValue("@lotnumber", History_LotNum)
            command.Parameters.AddWithValue("@ProcessName", Process)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form.DataGridView2.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form.DataGridView2.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 9, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 8)
            Next

            History_FirsBE_Table_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    '========================< FOR AddDelete_Associate_Form >==========================

    Sub AddDelete_Associate_Table_Design()
        With AddDelete_Associate_Form

            ' Rename column headers
            .DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("FullName").HeaderText = "List of Associate"

            .DataGridView1.Columns("DeleteButton").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            '.DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.Font = New Font(AddDelete_Associate_Form.DataGridView2.Font, FontStyle.Bold)
            '.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In AddDelete_Associate_Form.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub Load_ListofAssociate()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT * FROM VI_DataManagement_Associate_tb ORDER BY FullName ASC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            AddDelete_Associate_Form.DataGridView1.DataSource = table

            ' Prevent adding duplicate Edit column
            If AddDelete_Associate_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                AddDelete_Associate_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In AddDelete_Associate_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 16, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 15)
            Next

            AddDelete_Associate_Table_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Load_ListofAssociate_TextSearch()

        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter
            Dim query As String

            If String.IsNullOrEmpty(AddDelete_Associate_Form.txtSearch.Text) Then
                query = "SELECT * FROM VI_DataManagement_Associate_tb ORDER BY FullName ASC"
            Else
                query = "SELECT TOP 15 * FROM VI_DataManagement_Associate_tb WHERE FullName LIKE @Search ORDER BY FullName ASC"

            End If

            adap = New SqlDataAdapter(query, Dbconnection)

            If AddDelete_Associate_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & AddDelete_Associate_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            AddDelete_Associate_Form.DataGridView1.DataSource = Data

            ' Prevent adding duplicate Edit column
            If AddDelete_Associate_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                AddDelete_Associate_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In AddDelete_Associate_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 16, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 15)
            Next

            AddDelete_Associate_Table_Design()

        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub AddNew_Associate()
        Dim mycommand As String

        Dim name As String = AddDelete_Associate_Form.txtFN.Text & " " & AddDelete_Associate_Form.txtLN.Text
        name = name.Trim()

        Try
            ConOpen()
            mycommand = "INSERT INTO [VI_DataManagement_Associate_tb] ([FullName]) 
                                     VALUES (@fullname)"
            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@fullname", name)
                command.ExecuteNonQuery()
            End Using
            ConClose()

            MsgBox("A new associate has been successfully added.", MessageBoxIcon.Information)

            AddDelete_Associate_Form.txtFN.Clear()
            AddDelete_Associate_Form.txtLN.Clear()

            Load_ListofAssociate()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try


    End Sub

    Public Delete_ID As String

    Sub Delete_AssociateName()
        Try
            Dim query As String = "DELETE FROM VI_DataManagement_Associate_tb WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.Add("@id", SqlDbType.Int).Value = Delete_ID

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            MsgBox("The name of associate has been deleted successfully.", MsgBoxStyle.Information)

            Load_ListofAssociate()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)

        Finally
            ConClose()
        End Try
    End Sub

    '========================< FOR AddDelete_Associate_Form >==========================

    Public RejectType_For_FormLoad As Integer ' 1 = Dicing | 2 = First BE-VI


End Module