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

    Sub Get_Partnumber_Suggestion()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT PartNumber FROM VI_DataManagement_PartNumber_tb"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("PartNumber").ToString()
                column.Add(fullName)

            Next

            Main_FormD2.txtPartNum.AutoCompleteSource = AutoCompleteSource.CustomSource
            Main_FormD2.txtPartNum.AutoCompleteCustomSource = column
            Main_FormD2.txtPartNum.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub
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
                      FROM VI_DataManagement_DicingRej_tb ORDER BY Dicing_Rej_Type ASC"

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
                      FROM VI_DataManagement_FirstBE_Rej_tb ORDER BY FirstBE_Rej_Type ASC"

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
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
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
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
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


    '========================< FOR AddDelete_PN_Form >==========================

    Sub AddDelete_PN_Table_Design()
        With AddDelete_PN_Form

            ' Rename column headers
            .DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("PartNumber").HeaderText = "List of Part Number"

            .DataGridView1.Columns("DeleteButton").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            '.DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.Font = New Font(AddDelete_PN_Form.DataGridView2.Font, FontStyle.Bold)
            '.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            '.DataGridView1.Columns("Dicing_Rej_Type").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            .DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            .DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In AddDelete_PN_Form.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub Load_ListofPartNumber()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection


            command.CommandText = "SELECT * FROM VI_DataManagement_PartNumber_tb ORDER BY ID DESC"

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            AddDelete_PN_Form.DataGridView1.DataSource = table

            ' Prevent adding duplicate Edit column
            If AddDelete_PN_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                AddDelete_PN_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In AddDelete_PN_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            AddDelete_PN_Table_Design()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Load_ListofPartNumber_TextSearch()

        Try
            Dim Data As New DataTable
            Dim adap As New SqlDataAdapter
            Dim query As String

            If String.IsNullOrEmpty(AddDelete_PN_Form.txtSearch.Text) Then
                query = "SELECT * FROM VI_DataManagement_PartNumber_tb ORBER BY ID DESC"
            Else
                query = "SELECT TOP 10 * FROM VI_DataManagement_PartNumber_tb WHERE PartNumber LIKE @Search"

            End If

            adap = New SqlDataAdapter(query, Dbconnection)

            If AddDelete_PN_Form.txtSearch.Text <> "" Then
                adap.SelectCommand.Parameters.AddWithValue("@Search", "%" & AddDelete_PN_Form.txtSearch.Text & "%")
            End If

            ConOpen()
            adap.Fill(Data)
            ConClose()

            AddDelete_PN_Form.DataGridView1.DataSource = Data

            ' Prevent adding duplicate Edit column
            If AddDelete_PN_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                AddDelete_PN_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In AddDelete_PN_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            'AddDelete_PN_Table_Design()

        Catch ex As Exception
            'MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub AddNew_PartNumber()
        Dim mycommand As String

        Dim PN As String = AddDelete_PN_Form.txtPN.Text
        PN = PN.Trim()

        Try
            ConOpen()
            mycommand = "INSERT INTO [VI_DataManagement_PartNumber_tb] ([PartNumber]) 
                                     VALUES (@partnum)"
            Using command As New SqlCommand(mycommand, Dbconnection)
                command.Parameters.AddWithValue("@partnum", PN)
                command.ExecuteNonQuery()
            End Using
            ConClose()

            MsgBox("A new part number has been successfully added.", MessageBoxIcon.Information)

            AddDelete_PN_Form.txtPN.Clear()

            Load_ListofPartNumber()

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        End Try


    End Sub

    Public Delete_ID_for_PN As String

    Sub Delete_PartNumber()
        Try
            Dim query As String = "DELETE FROM VI_DataManagement_PartNumber_tb WHERE ID = @id"

            Using command As New SqlCommand(query, Dbconnection)
                command.Parameters.Add("@id", SqlDbType.Int).Value = Delete_ID_for_PN

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            MsgBox("The part number has been deleted successfully.", MsgBoxStyle.Information)

            Load_ListofPartNumber()
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)

        Finally
            ConClose()
        End Try
    End Sub


    '***********************************< Requreired Design of database data >***********************************
    '**********************< STARTING HERE >**********************


    '========================< FOR Main_FormD2 >==========================

    Sub Add_Data_toHistory()

        Try
            ConOpen()

            ' Loop 1 → 6 and insert directly
            For quadNum As Integer = 1 To 6
                Dim insertSql As String =
                "INSERT INTO VI_DataManagement_History_tb " &
                "([DateTime],[AssociateName],[Remarks],[Lot_Num],[Part_Num],[Quad_Num],[Good],[Reject],[Total],[Yield]) " &
                "VALUES (@DateTime,@name,@remarks,@lotnum,@partnum,@quadnum,@good,@reject,@total,@yield)"

                Using insertCmd As New SqlCommand(insertSql, Dbconnection)
                    insertCmd.Parameters.AddWithValue("@DateTime", DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"))
                    insertCmd.Parameters.AddWithValue("@name", Main_FormD2.txtName.Text)
                    insertCmd.Parameters.AddWithValue("@remarks", Main_FormD2.txtRemarks.Text)
                    insertCmd.Parameters.AddWithValue("@lotnum", Main_FormD2.txtLotNum.Text)
                    insertCmd.Parameters.AddWithValue("@partnum", Main_FormD2.txtPartNum.Text)

                    ' This is your 1–6 value
                    insertCmd.Parameters.AddWithValue("@quadnum", quadNum)

                    ' Use your form values for Good, Reject, Total, Yield
                    insertCmd.Parameters.AddWithValue("@good", LotOutput)
                    insertCmd.Parameters.AddWithValue("@reject", OverallTotalReject)
                    insertCmd.Parameters.AddWithValue("@total", CInt(Main_FormD2.txtQtyInput.Text))
                    insertCmd.Parameters.AddWithValue("@yield", LotYield)

                    insertCmd.ExecuteNonQuery()
                End Using
            Next

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try

    End Sub

    Sub Update_History_From_Dicing_WithArray()

        Try
            ConOpen()

            ' 1. Load all HistoryColumnName values from the DicingRej table
            Dim histCols As New List(Of String)()
            Dim selectColsSql As String = "SELECT HistoryColumnName FROM VI_DataManagement_DicingRej_tb"
            Using selCmd As New SqlCommand(selectColsSql, Dbconnection)
                Using rdr As SqlDataReader = selCmd.ExecuteReader()
                    While rdr.Read()
                        histCols.Add(rdr("HistoryColumnName").ToString())
                    End While
                End Using
            End Using

            ' Now histCols holds all column names from HistoryColumnName

            ' 2. Loop through each history column name and each Quad_1..Quad_6
            For Each histCol As String In histCols

                ' Optional: verify that histCol actually exists in History table
                ' (can be done once, e.g. by reading INFORMATION_SCHEMA.COLUMNS)

                For quadNum As Integer = 1 To 6
                    Dim colName As String = "Quad_" & quadNum

                    ' 3. Get the value from DicingRej for this histCol and quadNum
                    ' We can read it directly:
                    Dim valSql As String = "SELECT [" & colName & "] FROM VI_DataManagement_DicingRej_tb WHERE HistoryColumnName=@histcol"
                    Dim quadValue As Object
                    Using valCmd As New SqlCommand(valSql, Dbconnection)
                        valCmd.Parameters.AddWithValue("@histcol", histCol)
                        quadValue = valCmd.ExecuteScalar()
                    End Using
                    If quadValue Is DBNull.Value Then quadValue = 0

                    ' 4. Build dynamic UPDATE SQL with column name
                    Dim updateSql As String =
                    "UPDATE VI_DataManagement_History_tb " &
                    "SET [" & histCol & "] = @val " &
                    "WHERE Quad_Num=@quadnum AND Part_Num=@partnum AND Lot_Num=@lotnum"

                    Using updCmd As New SqlCommand(updateSql, Dbconnection)
                        updCmd.Parameters.AddWithValue("@val", quadValue)
                        updCmd.Parameters.AddWithValue("@quadnum", quadNum)
                        updCmd.Parameters.AddWithValue("@partnum", Main_FormD2.txtPartNum.Text)
                        updCmd.Parameters.AddWithValue("@lotnum", Main_FormD2.txtLotNum.Text)
                        updCmd.ExecuteNonQuery()
                    End Using

                Next
            Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally
            ConClose()
        End Try

    End Sub

    Sub Update_History_From_FirstBE_WithArray()

        Try
            ConOpen()

            ' 1. Load all HistoryColumnName values from the DicingRej table
            Dim histCols As New List(Of String)()
            Dim selectColsSql As String = "SELECT HistoryColumnName FROM VI_DataManagement_FirstBE_Rej_tb"
            Using selCmd As New SqlCommand(selectColsSql, Dbconnection)
                Using rdr As SqlDataReader = selCmd.ExecuteReader()
                    While rdr.Read()
                        histCols.Add(rdr("HistoryColumnName").ToString())
                    End While
                End Using
            End Using

            ' Now histCols holds all column names from HistoryColumnName

            ' 2. Loop through each history column name and each Quad_1..Quad_6
            For Each histCol As String In histCols

                ' Optional: verify that histCol actually exists in History table
                ' (can be done once, e.g. by reading INFORMATION_SCHEMA.COLUMNS)

                For quadNum As Integer = 1 To 6
                    Dim colName As String = "Quad_" & quadNum

                    ' 3. Get the value from DicingRej for this histCol and quadNum
                    ' We can read it directly:
                    Dim valSql As String = "SELECT [" & colName & "] FROM VI_DataManagement_FirstBE_Rej_tb WHERE HistoryColumnName=@histcol"
                    Dim quadValue As Object
                    Using valCmd As New SqlCommand(valSql, Dbconnection)
                        valCmd.Parameters.AddWithValue("@histcol", histCol)
                        quadValue = valCmd.ExecuteScalar()
                    End Using
                    If quadValue Is DBNull.Value Then quadValue = 0

                    ' 4. Build dynamic UPDATE SQL with column name
                    Dim updateSql As String =
                    "UPDATE VI_DataManagement_History_tb " &
                    "SET [" & histCol & "] = @val " &
                    "WHERE Quad_Num=@quadnum AND Part_Num=@partnum AND Lot_Num=@lotnum"

                    Using updCmd As New SqlCommand(updateSql, Dbconnection)
                        updCmd.Parameters.AddWithValue("@val", quadValue)
                        updCmd.Parameters.AddWithValue("@quadnum", quadNum)
                        updCmd.Parameters.AddWithValue("@partnum", Main_FormD2.txtPartNum.Text)
                        updCmd.Parameters.AddWithValue("@lotnum", Main_FormD2.txtLotNum.Text)
                        updCmd.ExecuteNonQuery()
                    End Using

                Next
            Next

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        Finally
            ConClose()
        End Try

    End Sub

    Public Sub InsertDicingRejToHistory()

        ' Load all rows from DicingRej table
        Dim dtDicing As New DataTable()
        Dim dtHistoryCols As New DataTable()

        Try
            ConOpen()

            ' 1. Get all data from VI_DataManagement_DicingRej_tb
            Using cmd As New SqlCommand("SELECT * FROM VI_DataManagement_DicingRej_tb", Dbconnection)
                Using adap As New SqlDataAdapter(cmd)
                    adap.Fill(dtDicing)
                End Using
            End Using

            ' 2. Get list of history column names from VI_DataManagement_History_tb
            Using cmd As New SqlCommand("SELECT HistoryColumnName FROM VI_DataManagement_History_tb", Dbconnection)
                Using adap As New SqlDataAdapter(cmd)
                    adap.Fill(dtHistoryCols)
                End Using
            End Using

            ' 3. For each row in DicingRej, build insert based on HistoryColumnName
            For Each dr As DataRow In dtDicing.Rows

                For Each histRow As DataRow In dtHistoryCols.Rows
                    Dim histColName As String = histRow("HistoryColumnName").ToString()

                    ' Check the column exists in dtDicing
                    If dtDicing.Columns.Contains(histColName) Then
                        Dim valueToInsert As Object = dr(histColName)

                        ' Insert into history table (assuming your history table has ValueColumn)
                        Dim insertSql As String =
                            "INSERT INTO VI_DataManagement_History_tb (HistoryColumnName, ValueColumn) " &
                            "VALUES (@HistoryColumnName, @ValueColumn)"

                        Using insertCmd As New SqlCommand(insertSql, Dbconnection)
                            insertCmd.Parameters.AddWithValue("@HistoryColumnName", histColName)
                            insertCmd.Parameters.AddWithValue("@ValueColumn", valueToInsert)
                            insertCmd.ExecuteNonQuery()
                        End Using
                    End If
                Next
            Next

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ConClose()
        End Try

    End Sub



    '========================< FOR History_Form2 >==========================

    Sub Get_PartnumberCombi_Suggestion_History2()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Part_Num, Lot_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Part_Num").ToString() & " || " & Data.Tables(0).Rows(i)("Lot_Num").ToString()
                column.Add(fullName)

            Next

            History_Form2.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            History_Form2.txtSearch.AutoCompleteCustomSource = column
            History_Form2.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_Partnumber_Suggestion_History2()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Part_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Part_Num").ToString()
                column.Add(fullName)

            Next

            History_Form2.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            History_Form2.txtSearch.AutoCompleteCustomSource = column
            History_Form2.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_LotNumber_Suggestion_History2()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Lot_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Lot_Num").ToString()
                column.Add(fullName)

            Next

            History_Form2.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            History_Form2.txtSearch.AutoCompleteCustomSource = column
            History_Form2.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub History2_TableDesign()
        With History_Form2

            '.DataGridView1.Columns("DateTime").Frozen = True
            '.DataGridView1.Columns("AssociateName").Frozen = True
            '.DataGridView1.Columns("Remarks").Frozen = True
            '.DataGridView1.Columns("Lot_Num").Frozen = True
            '.DataGridView1.Columns("Part_Num").Frozen = True
            '.DataGridView1.Columns("Good").Frozen = True
            '.DataGridView1.Columns("Reject").Frozen = True
            '.DataGridView1.Columns("Total").Frozen = True
            '.DataGridView1.Columns("Yield").Frozen = True

            ' Rename column headers
            '.DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("Quad_Num").Visible = True
            .DataGridView1.Columns("DateTime").HeaderText = "Date and Time"
            .DataGridView1.Columns("AssociateName").HeaderText = "Associate Name"
            .DataGridView1.Columns("Lot_Num").HeaderText = "Lot number"
            .DataGridView1.Columns("Part_Num").HeaderText = "Part number"
            .DataGridView1.Columns("Quad_Num").HeaderText = "Quad number"
            .DataGridView1.Columns("Yield").HeaderText = "Yield (%)"

            'Dicing Rejects
            .DataGridView1.Columns("Buy_off_Sampkes_Before_Tin_Dip").HeaderText = "Buy off Samples Before Tin Dip"
            .DataGridView1.Columns("Cross_Section_Sample").HeaderText = "Cross Section Sample"
            .DataGridView1.Columns("In_Process").HeaderText = "In Process"
            .DataGridView1.Columns("Damaged_Body").HeaderText = "Damaged Body"
            .DataGridView1.Columns("Deep_Cut").HeaderText = "Deep Cut"
            .DataGridView1.Columns("Dicing_Burrs").HeaderText = "Dicing Burrs"
            .DataGridView1.Columns("Dicing_Fly_Off").HeaderText = "Dicing Fly Off"
            .DataGridView1.Columns("Floor_Scrap").HeaderText = "Floor Scrap"
            .DataGridView1.Columns("Hole_on_Cavity").HeaderText = "Hole on Cavity"
            .DataGridView1.Columns("Offset_Cut").HeaderText = "Offset Cut"
            .DataGridView1.Columns("Scratch_on_Body").HeaderText = "Scratch on Body"
            .DataGridView1.Columns("Scratch_on_Terminal").HeaderText = "Scratch on Terminal"
            .DataGridView1.Columns("Shallow_Cut").HeaderText = "Shallow Cut"
            .DataGridView1.Columns("Slant_Cut").HeaderText = "Slant Cut"
            .DataGridView1.Columns("Thin_Side").HeaderText = "Thin Side"

            'First BE-VI Rejects
            .DataGridView1.Columns("Castellation_Seep").HeaderText = "Castellation Seep"
            .DataGridView1.Columns("Chemical_Seep").HeaderText = "Chemical Seep"
            .DataGridView1.Columns("Contamination_on_Body_and_Marking").HeaderText = "Contamination on Body"
            .DataGridView1.Columns("Contamination_on_Epoxy").HeaderText = "Epoxy Contamination"
            .DataGridView1.Columns("Contamination_on_Terminal").HeaderText = "Contamination on Terminal"
            .DataGridView1.Columns("Delamination").HeaderText = "Delamination"
            .DataGridView1.Columns("Epoxy_Burrs").HeaderText = "Epoxy Burrs"
            .DataGridView1.Columns("Excess_Plating").HeaderText = "Excess Plating"
            .DataGridView1.Columns("Icicles").HeaderText = "Icicles"
            .DataGridView1.Columns("No_Wire").HeaderText = "No Wire"
            .DataGridView1.Columns("Off_Centered_Terminal").HeaderText = "Off Centered Terminal"
            .DataGridView1.Columns("Offset_Layer").HeaderText = "Offset Layer"
            .DataGridView1.Columns("Offset_Wire").HeaderText = "Offset Wire"
            .DataGridView1.Columns("Plating_Peel_Off").HeaderText = "Plating Peel Off"
            .DataGridView1.Columns("Plating_Voids").HeaderText = "Plating Voids"
            .DataGridView1.Columns("Poor_Marking").HeaderText = "Poor Marking"
            .DataGridView1.Columns("Poor_Plating").HeaderText = "Poor Plating"
            .DataGridView1.Columns("Rough_Plating").HeaderText = "Rough Plating"
            .DataGridView1.Columns("Squeeze_Out").HeaderText = "Squeeze Out"
            .DataGridView1.Columns("Twin_Fuse").HeaderText = "Twin Fuse"
            .DataGridView1.Columns("Unbalanced_Terminal").HeaderText = "Unbalanced Terminal"
            .DataGridView1.Columns("Under_Etched").HeaderText = "Under Etched"
            .DataGridView1.Columns("Wire_Burrs").HeaderText = "Wire Burrs"
            .DataGridView1.Columns("Others").HeaderText = "Others"


            '.DataGridView1.Columns("RejectType").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            '.DataGridView1.Columns("RejectType").DefaultCellStyle.Font = New Font(History_Form.DataGridView2.Font, FontStyle.Bold)
            .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

            .DataGridView1.Columns("Buy_off_Sampkes_Before_Tin_Dip").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("Cross_Section_Sample").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("Contamination_on_Body_and_Marking").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            '' Style alternating row colors
            '.DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            '.DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            '.DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            '.DataGridView1.EnableHeadersVisualStyles = False
            '.DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In History_Form2.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub Show_Data_ByDate()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others, 
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE DateTime BETWEEN @StartDate AND @EndDate 
                                   ORDER BY DateTime DESC"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub GetHistory2()

        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE Part_Num = @part AND Lot_Num = @lot ORDER BY DateTime DESC"

            command.Parameters.AddWithValue("@part", History_PartNum)
            command.Parameters.AddWithValue("@lot", History_LotNum)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_ByDate_Category(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others, 
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE DateTime BETWEEN @StartDate AND @EndDate
                                   AND  " & ColumnName & " LIKE @Categ_srch
                                   ORDER BY DateTime DESC"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_Category_WithLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT TOP 20 
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others, 
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE " & ColumnName & " LIKE @Categ_srch
                                   ORDER BY DateTime DESC"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_Category_NoLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others, 
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE " & ColumnName & " LIKE @Categ_srch
                                   ORDER BY DateTime DESC"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub GetHistory2_Category(ColumnName As String)

        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        Quad_Num, 
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(Buy_off_Sampkes_Before_Tin_Dip, 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(Cross_Section_Sample, 'N0') AS Cross_Section_Sample,
                                        FORMAT(In_Process, 'N0') AS In_Process,
                                        FORMAT(Chipping, 'N0') AS Chipping,
                                        FORMAT(Damaged_Body, 'N0') AS Damaged_Body,
                                        FORMAT(Deep_Cut, 'N0') AS Deep_Cut,
                                        FORMAT(Dicing_Burrs, 'N0') AS Dicing_Burrs,
                                        FORMAT(Dicing_Fly_Off, 'N0') AS Dicing_Fly_Off,
                                        FORMAT(Floor_Scrap, 'N0') AS Floor_Scrap,
                                        FORMAT(Hole_on_Cavity, 'N0') AS Hole_on_Cavity,
                                        FORMAT(Offset_Cut, 'N0') AS Offset_Cut,
                                        FORMAT(Scratch_on_Body, 'N0') AS Scratch_on_Body,
                                        FORMAT(Scratch_on_Terminal, 'N0') AS Scratch_on_Terminal,
                                        FORMAT(Shallow_Cut, 'N0') AS Shallow_Cut,
                                        FORMAT(Slant_Cut, 'N0') AS Slant_Cut,
                                        FORMAT(Thin_Side, 'N0') AS Thin_Side,
                                        FORMAT(Castellation_Seep, 'N0') AS Castellation_Seep,
                                        FORMAT(Chemical_Seep, 'N0') AS Chemical_Seep,
                                        FORMAT(Contamination_on_Body_and_Marking, 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(Contamination_on_Epoxy, 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(Contamination_on_Terminal, 'N0') AS Contamination_on_Terminal,
                                        FORMAT(Delamination, 'N0') AS Delamination,
                                        FORMAT(Epoxy_Burrs, 'N0') AS Epoxy_Burrs,
                                        FORMAT(Excess_Plating, 'N0') AS Excess_Plating,
                                        FORMAT(Icicles, 'N0') AS Icicles,
                                        FORMAT(No_Wire, 'N0') AS No_Wire,
                                        FORMAT(Off_Centered_Terminal, 'N0') AS Off_Centered_Terminal,
                                        FORMAT(Offset_Layer, 'N0') AS Offset_Layer,
                                        FORMAT(Offset_Wire, 'N0') AS Offset_Wire,
                                        FORMAT(Plating_Peel_Off, 'N0') AS Plating_Peel_Off,
                                        FORMAT(Plating_Voids, 'N0') AS Plating_Voids,
                                        FORMAT(Poor_Marking, 'N0') AS Poor_Marking,
                                        FORMAT(Poor_Plating, 'N0') AS Poor_Plating,
                                        FORMAT(Rough_Plating, 'N0') AS Rough_Plating,
                                        FORMAT(Squeeze_Out, 'N0') AS Squeeze_Out,
                                        FORMAT(Twin_Fuse, 'N0') AS Twin_Fuse,
                                        FORMAT(Unbalanced_Terminal, 'N0') AS Unbalanced_Terminal,
                                        FORMAT(Under_Etched, 'N0') AS Under_Etched,
                                        FORMAT(Wire_Burrs, 'N0') AS Wire_Burrs,
                                        FORMAT(Others, 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                   FROM VI_DataManagement_History_tb WHERE  " & ColumnName & " LIKE @Categ_srch ORDER BY DateTime DESC"

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@part", History_PartNum)
            command.Parameters.AddWithValue("@lot", History_LotNum)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)

            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 12, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    '====< SUM ALL Quads >====

    Public SUM_Button As Integer ' 1 = SUM | 2 = Per-Quad

    Sub History2_TableDesign_ByDate_SUM()
        With History_Form2

            '.DataGridView1.Columns("DateTime").Frozen = True
            '.DataGridView1.Columns("AssociateName").Frozen = True
            '.DataGridView1.Columns("Remarks").Frozen = True
            '.DataGridView1.Columns("Lot_Num").Frozen = True
            '.DataGridView1.Columns("Part_Num").Frozen = True
            '.DataGridView1.Columns("Good").Frozen = True
            '.DataGridView1.Columns("Reject").Frozen = True
            '.DataGridView1.Columns("Total").Frozen = True
            '.DataGridView1.Columns("Yield").Frozen = True

            ' Rename column headers
            '.DataGridView1.Columns("ID").Visible = False
            .DataGridView1.Columns("Quad_Num").Visible = False
            .DataGridView1.Columns("DateTime").HeaderText = "Date and Time"
            .DataGridView1.Columns("AssociateName").HeaderText = "Associate Name"
            .DataGridView1.Columns("Lot_Num").HeaderText = "Lot number"
            .DataGridView1.Columns("Part_Num").HeaderText = "Part number"
            .DataGridView1.Columns("Yield").HeaderText = "Yield (%)"

            'Dicing Rejects
            .DataGridView1.Columns("Buy_off_Sampkes_Before_Tin_Dip").HeaderText = "Buy off Samples Before Tin Dip"
            .DataGridView1.Columns("Cross_Section_Sample").HeaderText = "Cross Section Sample"
            .DataGridView1.Columns("In_Process").HeaderText = "In Process"
            .DataGridView1.Columns("Damaged_Body").HeaderText = "Damaged Body"
            .DataGridView1.Columns("Deep_Cut").HeaderText = "Deep Cut"
            .DataGridView1.Columns("Dicing_Burrs").HeaderText = "Dicing Burrs"
            .DataGridView1.Columns("Dicing_Fly_Off").HeaderText = "Dicing Fly Off"
            .DataGridView1.Columns("Floor_Scrap").HeaderText = "Floor Scrap"
            .DataGridView1.Columns("Hole_on_Cavity").HeaderText = "Hole on Cavity"
            .DataGridView1.Columns("Offset_Cut").HeaderText = "Offset Cut"
            .DataGridView1.Columns("Scratch_on_Body").HeaderText = "Scratch on Body"
            .DataGridView1.Columns("Scratch_on_Terminal").HeaderText = "Scratch on Terminal"
            .DataGridView1.Columns("Shallow_Cut").HeaderText = "Shallow Cut"
            .DataGridView1.Columns("Slant_Cut").HeaderText = "Slant Cut"
            .DataGridView1.Columns("Thin_Side").HeaderText = "Thin Side"

            'First BE-VI Rejects
            .DataGridView1.Columns("Castellation_Seep").HeaderText = "Castellation Seep"
            .DataGridView1.Columns("Chemical_Seep").HeaderText = "Chemical Seep"
            .DataGridView1.Columns("Contamination_on_Body_and_Marking").HeaderText = "Contamination on Body"
            .DataGridView1.Columns("Contamination_on_Epoxy").HeaderText = "Epoxy Contamination"
            .DataGridView1.Columns("Contamination_on_Terminal").HeaderText = "Contamination on Terminal"
            .DataGridView1.Columns("Delamination").HeaderText = "Delamination"
            .DataGridView1.Columns("Epoxy_Burrs").HeaderText = "Epoxy Burrs"
            .DataGridView1.Columns("Excess_Plating").HeaderText = "Excess Plating"
            .DataGridView1.Columns("Icicles").HeaderText = "Icicles"
            .DataGridView1.Columns("No_Wire").HeaderText = "No Wire"
            .DataGridView1.Columns("Off_Centered_Terminal").HeaderText = "Off Centered Terminal"
            .DataGridView1.Columns("Offset_Layer").HeaderText = "Offset Layer"
            .DataGridView1.Columns("Offset_Wire").HeaderText = "Offset Wire"
            .DataGridView1.Columns("Plating_Peel_Off").HeaderText = "Plating Peel Off"
            .DataGridView1.Columns("Plating_Voids").HeaderText = "Plating Voids"
            .DataGridView1.Columns("Poor_Marking").HeaderText = "Poor Marking"
            .DataGridView1.Columns("Poor_Plating").HeaderText = "Poor Plating"
            .DataGridView1.Columns("Rough_Plating").HeaderText = "Rough Plating"
            .DataGridView1.Columns("Squeeze_Out").HeaderText = "Squeeze Out"
            .DataGridView1.Columns("Twin_Fuse").HeaderText = "Twin Fuse"
            .DataGridView1.Columns("Unbalanced_Terminal").HeaderText = "Unbalanced Terminal"
            .DataGridView1.Columns("Under_Etched").HeaderText = "Under Etched"
            .DataGridView1.Columns("Wire_Burrs").HeaderText = "Wire Burrs"
            .DataGridView1.Columns("Others").HeaderText = "Others"


            '.DataGridView1.Columns("RejectType").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            '.DataGridView1.Columns("RejectType").DefaultCellStyle.Font = New Font(History_Form.DataGridView2.Font, FontStyle.Bold)
            .DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            .DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

            .DataGridView1.Columns("Buy_off_Sampkes_Before_Tin_Dip").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("Cross_Section_Sample").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .DataGridView1.Columns("Contamination_on_Body_and_Marking").DefaultCellStyle.WrapMode = DataGridViewTriState.True

            '' Style alternating row colors
            '.DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            '.DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            '.DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            '.DataGridView1.EnableHeadersVisualStyles = False
            '.DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)

            For Each col As DataGridViewColumn In History_Form2.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub
    Sub Show_Data_ByDate_SUM()
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    DateTime BETWEEN @StartDate AND @EndDate 
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, Lot_Num, Part_Num, Good, Reject, Total, Yield 
                               ORDER BY DateTime DESC;"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            'Dim st As TimeSpan = History_Form2.dtpStartTime.Value.TimeOfDay
            'Dim et As TimeSpan = History_Form2.dtpEndTime.Value.TimeOfDay

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_ByDate_SUM_Category(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    DateTime BETWEEN @StartDate AND @EndDate AND  " & ColumnName & " LIKE @Categ_srch
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, Lot_Num, Part_Num, Good, Reject, Total, Yield 
                               ORDER BY DateTime DESC;"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            'Dim st As TimeSpan = History_Form2.dtpStartTime.Value.TimeOfDay
            'Dim et As TimeSpan = History_Form2.dtpEndTime.Value.TimeOfDay

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_SUM_Category_WithLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT TOP 20 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    " & ColumnName & " LIKE @Categ_srch
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, Lot_Num, Part_Num, Good, Reject, Total, Yield 
                               ORDER BY DateTime DESC;"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            'Dim st As TimeSpan = History_Form2.dtpStartTime.Value.TimeOfDay
            'Dim et As TimeSpan = History_Form2.dtpEndTime.Value.TimeOfDay

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Show_Data_SUM_Category_NoLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    " & ColumnName & " LIKE @Categ_srch
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, Lot_Num, Part_Num, Good, Reject, Total, Yield 
                               ORDER BY DateTime DESC;"

            'Dim startDate As DateTime = History_Form2.dtpStartDate.Value.Date
            'Dim endDate As DateTime = History_Form2.dtpEndDate.Value.Date.AddDays(1)

            'Dim st As TimeSpan = History_Form2.dtpStartTime.Value.TimeOfDay
            'Dim et As TimeSpan = History_Form2.dtpEndTime.Value.TimeOfDay

            Dim startDateTime As DateTime = History_Form2.dtpStartDate.Value.Date + History_Form2.dtpStartTime.Value.TimeOfDay
            Dim endDateTime As DateTime = History_Form2.dtpEndDate.Value.Date + History_Form2.dtpEndTime.Value.TimeOfDay

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@StartDate", startDateTime)
            command.Parameters.AddWithValue("@EndDate", endDateTime)
            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub GetHistory2_SUM()

        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE Part_Num = @part AND Lot_Num = @lot 
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, Lot_Num, Part_Num, Good, Reject, Total, Yield;"

            command.Parameters.AddWithValue("@part", History_PartNum)
            command.Parameters.AddWithValue("@lot", History_LotNum)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub GetHistory2_SUM_Category(ColumnName As String)

        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        Lot_Num, 
                                        Part_Num, 
                                        FORMAT(SUM(Quad_Num), 'N0') AS Quad_Num,
                                        Good, 
                                        Reject, 
                                        Total, 
                                        Yield, 
                                        Remarks, 
                                        FORMAT(SUM(Buy_off_Sampkes_Before_Tin_Dip), 'N0') AS Buy_off_Sampkes_Before_Tin_Dip,
                                        FORMAT(SUM(Cross_Section_Sample), 'N0') AS Cross_Section_Sample,
                                        FORMAT(SUM(In_Process), 'N0') AS In_Process,
                                        FORMAT(SUM(Chipping), 'N0') AS Chipping,
                                        FORMAT(SUM(Damaged_Body), 'N0') AS Damaged_Body,
                                        FORMAT(SUM(Deep_Cut), 'N0') AS Deep_Cut,
                                        FORMAT(SUM(Dicing_Burrs), 'N0') AS Dicing_Burrs,
                                        FORMAT(SUM(Dicing_Fly_Off), 'N0') AS Dicing_Fly_Off,
                                        FORMAT(SUM(Floor_Scrap), 'N0') AS Floor_Scrap,
                                        FORMAT(SUM(Hole_on_Cavity), 'N0') AS Hole_on_Cavity,
                                        FORMAT(SUM(Offset_Cut), 'N0') AS Offset_Cut,
                                        FORMAT(SUM(Scratch_on_Body), 'N0') AS Scratch_on_Body,
                                        FORMAT(SUM(Scratch_on_Terminal), 'N0') AS Scratch_on_Terminal,
                                        FORMAT(SUM(Shallow_Cut), 'N0') AS Shallow_Cut,
                                        FORMAT(SUM(Slant_Cut), 'N0') AS Slant_Cut,
                                        FORMAT(SUM(Thin_Side), 'N0') AS Thin_Side,
                                        FORMAT(SUM(Castellation_Seep), 'N0') AS Castellation_Seep,
                                        FORMAT(SUM(Chemical_Seep), 'N0') AS Chemical_Seep,
                                        FORMAT(SUM(Contamination_on_Body_and_Marking), 'N0') AS Contamination_on_Body_and_Marking,
                                        FORMAT(SUM(Contamination_on_Epoxy), 'N0') AS Contamination_on_Epoxy,
                                        FORMAT(SUM(Contamination_on_Terminal), 'N0') AS Contamination_on_Terminal,
                                        FORMAT(SUM(Delamination), 'N0') AS Delamination,
                                        FORMAT(SUM(Epoxy_Burrs), 'N0') AS Epoxy_Burrs,
                                        FORMAT(SUM(Excess_Plating), 'N0') AS Excess_Plating,
                                        FORMAT(SUM(Icicles), 'N0') AS Icicles,
                                        FORMAT(SUM(No_Wire), 'N0') AS No_Wire,
                                        FORMAT(SUM(Off_Centered_Terminal), 'N0') AS Off_Centered_Terminal,
                                        FORMAT(SUM(Offset_Layer), 'N0') AS Offset_Layer,
                                        FORMAT(SUM(Offset_Wire), 'N0') AS Offset_Wire,
                                        FORMAT(SUM(Plating_Peel_Off), 'N0') AS Plating_Peel_Off,
                                        FORMAT(SUM(Plating_Voids), 'N0') AS Plating_Voids,
                                        FORMAT(SUM(Poor_Marking), 'N0') AS Poor_Marking,
                                        FORMAT(SUM(Poor_Plating), 'N0') AS Poor_Plating,
                                        FORMAT(SUM(Rough_Plating), 'N0') AS Rough_Plating,
                                        FORMAT(SUM(Squeeze_Out), 'N0') AS Squeeze_Out,
                                        FORMAT(SUM(Twin_Fuse), 'N0') AS Twin_Fuse,
                                        FORMAT(SUM(Unbalanced_Terminal), 'N0') AS Unbalanced_Terminal,
                                        FORMAT(SUM(Under_Etched), 'N0') AS Under_Etched,
                                        FORMAT(SUM(Wire_Burrs), 'N0') AS Wire_Burrs,
                                        FORMAT(SUM(Others), 'N0') AS Others,
                                        DateTime,
                                        AssociateName
                                FROM VI_DataManagement_History_tb 
                                WHERE " & ColumnName & " LIKE @Categ_srch 
                                GROUP BY 
                                    DateTime, AssociateName, Remarks, " & ColumnName & ", Good, Reject, Total, Yield;"

            Dim Categ_search As String = History_Form2.txtSearch.Text

            command.Parameters.AddWithValue("@Categ_srch", Categ_search)
            command.Parameters.AddWithValue("@part", History_PartNum)
            command.Parameters.AddWithValue("@lot", History_LotNum)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            History_Form2.DataGridView1.DataSource = table

            ' Format DataGridView
            For Each column As DataGridViewColumn In History_Form2.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            History2_TableDesign_ByDate_SUM()

        End If

        ' Close connection
        ConClose()
    End Sub


    '========================< FOR EditLot_Form >==========================

    Sub EditForm_TableDesign()
        With EditLot_Form


            '.DataGridView1.Columns("DateTime").Visible = False
            '.DataGridView1.Columns("AssociateName").Visible = False
            .DataGridView1.Columns("DateTime").HeaderText = "Date and Time"
            .DataGridView1.Columns("Lot_Num").HeaderText = "Lot number"
            .DataGridView1.Columns("Part_Num").HeaderText = "Part number"
            .DataGridView1.Columns("AssociateName").HeaderText = "Associate Name"

            '.DataGridView1.Columns("RejectType").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            '.DataGridView1.Columns("RejectType").DefaultCellStyle.Font = New Font(History_Form.DataGridView2.Font, FontStyle.Bold)

            '.DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            '.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnMode.AllCells

            ' Style alternating row colors
            .DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(223, 228, 234)
            '.DataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(9, 132, 227)
            '.DataGridView1.DefaultCellStyle.SelectionForeColor = Color.White
            .DataGridView1.EnableHeadersVisualStyles = False
            '.DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 104, 169)
            .DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
            .DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            For Each col As DataGridViewColumn In EditLot_Form.DataGridView1.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next

        End With
    End Sub

    Sub EditForm_Data_WithLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT TOP 20 
                                        DateTime,
                                        Lot_Num, 
                                        Part_Num, 
                                        AssociateName 
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    " & ColumnName & " LIKE @Categ_srch
                                GROUP BY 
                                    DateTime, Lot_Num, Part_Num, AssociateName 
                               ORDER BY DateTime DESC;"

            Dim Categ_search As String = EditLot_Form.txtSearch.Text

            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            EditLot_Form.DataGridView1.DataSource = table

            ' Prevent adding duplicate Edit column
            If EditLot_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                EditLot_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In EditLot_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            EditForm_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub EditForm_Data_NoLimit(ColumnName As String)
        Dim command As New SqlCommand("", Dbconnection)
        Dim table As New DataTable

        ' Open SQL connection
        ConOpen()

        If Dbconnection.State = ConnectionState.Open Then
            command.Connection = Dbconnection

            command.CommandText = "SELECT 
                                        DateTime,
                                        Lot_Num, 
                                        Part_Num, 
                                        AssociateName 
                                FROM VI_DataManagement_History_tb 
                                WHERE
                                    " & ColumnName & " LIKE @Categ_srch
                                GROUP BY 
                                    DateTime, Lot_Num, Part_Num, AssociateName 
                               ORDER BY DateTime DESC;"

            Dim Categ_search As String = EditLot_Form.txtSearch.Text

            command.Parameters.AddWithValue("@Categ_srch", Categ_search)


            Dim rdr As SqlDataReader = command.ExecuteReader()
            table.Load(rdr)

            ' Bind data to DataGridView
            EditLot_Form.DataGridView1.DataSource = table

            ' Prevent adding duplicate Edit column
            If EditLot_Form.DataGridView1.Columns("DeleteButton") Is Nothing Then
                Dim deleteColumn As New DataGridViewButtonColumn()
                deleteColumn.Name = "DeleteButton"
                deleteColumn.HeaderText = "Delete"
                deleteColumn.Text = "Delete"
                deleteColumn.UseColumnTextForButtonValue = True
                EditLot_Form.DataGridView1.Columns.Add(deleteColumn)
            End If

            ' Format DataGridView
            For Each column As DataGridViewColumn In EditLot_Form.DataGridView1.Columns
                column.HeaderCell.Style.Font = New Font("MS Reference Sans Serif", 11, FontStyle.Bold)
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                column.DefaultCellStyle.Font = New Font("MS Reference Sans Serif", 10)
            Next

            EditForm_TableDesign()

        End If

        ' Close connection
        ConClose()
    End Sub

    Sub Get_PartnumberCombi_Suggestion_EditForm()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Part_Num, Lot_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Part_Num").ToString() & " || " & Data.Tables(0).Rows(i)("Lot_Num").ToString()
                column.Add(fullName)

            Next

            EditLot_Form.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditLot_Form.txtSearch.AutoCompleteCustomSource = column
            EditLot_Form.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_Partnumber_Suggestion_EditForm()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Part_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Part_Num").ToString()
                column.Add(fullName)

            Next

            EditLot_Form.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditLot_Form.txtSearch.AutoCompleteCustomSource = column
            EditLot_Form.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Get_LotNumber_Suggestion_EditForm()

        Try
            Dim MyData As String
            Dim cmd As New SqlCommand
            Dim adap As New SqlDataAdapter
            Dim Data As New DataSet

            ConOpen()

            MyData = "SELECT Lot_Num FROM VI_DataManagement_History_tb ORDER BY DateTime DESC"
            cmd.Connection = Dbconnection
            cmd.CommandText = MyData
            adap.SelectCommand = cmd

            adap.Fill(Data)

            Dim column As New AutoCompleteStringCollection

            For i As Integer = 0 To Data.Tables(0).Rows.Count - 1
                Dim fullName As String = Data.Tables(0).Rows(i)("Lot_Num").ToString()
                column.Add(fullName)

            Next

            EditLot_Form.txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
            EditLot_Form.txtSearch.AutoCompleteCustomSource = column
            EditLot_Form.txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest

        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            ConClose()
        End Try
    End Sub

    Public EditRef_Date As String
    Public EditRef_Name As String
    Public EditRef_PN As String
    Public EditRef_LN As String
    Sub Get_Edit_Ref()
        Try
            If EditLot_Form.DataGridView1.SelectedCells.Count > 0 Then
                Dim selectedRowIndex As Integer = EditLot_Form.DataGridView1.SelectedCells(0).RowIndex

                If selectedRowIndex >= 0 Then
                    Dim selectedRow As DataGridViewRow = EditLot_Form.DataGridView1.Rows(selectedRowIndex)

                    Dim dt As DateTime = Convert.ToDateTime(selectedRow.Cells("DateTime").Value)
                    Dim name As String = selectedRow.Cells("AssociateName").Value?.ToString()
                    Dim lot As String = selectedRow.Cells("Lot_Num").Value?.ToString()

                    If name IsNot Nothing AndAlso lot IsNot Nothing Then
                        Using command As New SqlCommand(), adap As New SqlDataAdapter()
                            Dim data As New DataTable
                            ConOpen()

                            command.Connection = Dbconnection
                            command.CommandText = "SELECT * FROM VI_DataManagement_History_tb 
                                               WHERE [DateTime] = @dt 
                                               AND AssociateName = @name 
                                               AND Lot_Num = @lot"

                            command.Parameters.Add("@dt", SqlDbType.DateTime).Value = dt
                            command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name
                            command.Parameters.Add("@lot", SqlDbType.NVarChar, 100).Value = lot

                            adap.SelectCommand = command
                            adap.Fill(data)

                            If data.Rows.Count > 0 Then
                                EditRef_Date = CDate(data.Rows(0).Item("DateTime"))
                                EditRef_Name = data.Rows(0).Item("AssociateName").ToString()
                                EditRef_PN = data.Rows(0).Item("Part_Num").ToString()
                                EditRef_LN = data.Rows(0).Item("Lot_Num").ToString()

                                Console.WriteLine($"Date: {EditRef_Date}{vbNewLine}Name: {EditRef_Name}{vbNewLine}Lot: {EditRef_LN}{vbNewLine}PN: {EditRef_PN}")

                                EditData_Form.txtPN.Text = EditRef_PN
                                EditData_Form.txtLN.Text = EditRef_LN
                            End If
                        End Using
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ConClose()
        End Try
    End Sub

    Sub Update_LotNumber()
        Try

            Dim Newlot As String = EditData_Form.txtNewLot.Text

            Dim query As String = "UPDATE VI_DataManagement_History_tb SET Lot_Num = @New 
                                    WHERE DateTime = @dt AND AssociateName = @name AND Part_Num = @pn"

            Using command As New SqlCommand(query, Dbconnection)

                command.Parameters.AddWithValue("@New", Newlot)
                command.Parameters.AddWithValue("@dt", EditRef_Date)
                command.Parameters.AddWithValue("@name", EditRef_Name)
                command.Parameters.AddWithValue("@pn", EditRef_PN)

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            ConClose()

            EditData_Form.txtNewLot.Clear()

            EditData_Form.Close()

            With EditLot_Form
                .txtSearch.Clear()

                .DataGridView1.DataSource = Nothing
                .DataGridView1.Rows.Clear()

                .cboSearch.Text = Nothing
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Public Delete_Ref_Date As Date
    Public Delete_Ref_Name As String
    Public Delete_Ref_PN As String
    Public Delete_Ref_LN As String

    Sub Delete_LotData()
        Try
            Dim query As String = "DELETE FROM VI_DataManagement_History_tb WHERE DateTime LIKE @Ref_Date AND AssociateName LIKE @Ref_Name AND 
                                   Part_Num LIKE @Ref_PN AND Lot_Num LIKE @Ref_LN"

            Using command As New SqlCommand(query, Dbconnection)

                ' New parameters
                command.Parameters.Add("@Ref_Date", SqlDbType.DateTime).Value = Delete_Ref_Date
                command.Parameters.Add("@Ref_Name", SqlDbType.NVarChar).Value = Delete_Ref_Name
                command.Parameters.Add("@Ref_PN", SqlDbType.NVarChar).Value = Delete_Ref_PN
                command.Parameters.Add("@Ref_LN", SqlDbType.NVarChar).Value = Delete_Ref_LN

                ConOpen()
                command.ExecuteNonQuery()
            End Using

            MsgBox("The lot data has been deleted successfully.", MsgBoxStyle.Information)

            With EditLot_Form
                .txtSearch.Clear()

                .DataGridView1.DataSource = Nothing
                .DataGridView1.Rows.Clear()
                .DataGridView1.Columns.Clear()

                .cboSearch.Text = Nothing
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)

        Finally
            ConClose()
        End Try
    End Sub

End Module