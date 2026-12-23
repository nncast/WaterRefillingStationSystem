Imports CrystalDecisions.CrystalReports.Engine
Imports Sash.UI.Controls

Public Class A9_Report
    ' Made with the page, so a missing Crystal Reports runtime is reported when
    ' Report is opened (see AdminDashboard) and not halfway through a report.
    Private current As ReportDocument = New RPTSales()

    ' True while the code, not the user, changes the dates.
    Private settingDates As Boolean = False

    Private Sub A_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbreporttype.Items.AddRange(New Object() {"Sales Report", "Inventory Report"})
        cmbperiod.Items.AddRange(New Object() {"All dates", "Today", "This week", "This month", "Last month", "This year", "Chosen dates"})
        cmbordertype.Items.AddRange(New Object() {"All", "Delivery", "Pickup"})
        cmbpayment.Items.AddRange(New Object() {"All", "Full", "Partial", "Unpaid"})
        cmbstock.Items.AddRange(New Object() {"Any stock level", "Low or out of stock", "Out of stock"})
        cmbstatus.Items.AddRange(New Object() {"Active and inactive", "Active", "Inactive"})
        LoadFilters()
        cmbreporttype.SelectedIndex = 0
        ClearFilters()
    End Sub

    ' Fills the lists that come from the database. The page is kept open, so the
    ' dashboard calls this each time Report is shown; what was chosen stays.
    Public Sub LoadFilters()
        FillList(cmbcustomer, "All customers", "SELECT custid AS id, fullname AS name FROM tblcustomers ORDER BY fullname")
        FillList(cmbstaff, "Everyone", "SELECT userid AS id, CONCAT(fname, ' ', lname) AS name FROM tblusers ORDER BY fname, lname")
        FillList(cmbcategory, "All categories", "SELECT categoryid AS id, name FROM tblproductcategories ORDER BY name")
    End Sub

    Private Sub FillList(list As SashComboBox, everything As String, sql As String)
        Dim chosen As Integer = ChosenId(list)
        Dim rows As New DataTable()
        rows.Columns.Add("id", GetType(Integer))
        rows.Columns.Add("name", GetType(String))
        rows.Rows.Add(0, everything)

        GetQuery(sql, "reportfilter")
        For Each row As DataRow In ds.Tables("reportfilter").Rows
            rows.Rows.Add(CInt(row("id")), row("name").ToString())
        Next

        list.DataSource = rows
        list.DisplayMember = "name"
        list.ValueMember = "id"
        list.SelectedValue = chosen
        If list.SelectedIndex < 0 Then list.SelectedIndex = 0   ' deleted since
    End Sub

    Private Function ChosenId(list As SashComboBox) As Integer
        If list.SelectedValue Is Nothing OrElse Not IsNumeric(list.SelectedValue) Then Return 0
        Return CInt(list.SelectedValue)
    End Function

    ' What was chosen in a list whose first line means "no filter".
    Private Function Chosen(list As SashComboBox) As String
        Return If(list.SelectedIndex > 0, list.Text, "")
    End Function

    Private Sub ClearFilters()
        cmbperiod.SelectedIndex = 0
        ApplyPeriod()
        For Each list As SashComboBox In {cmbcustomer, cmbordertype, cmbpayment, cmbstaff, cmbcategory, cmbstock, cmbstatus}
            list.SelectedIndex = 0
        Next
        ClearErrors(Me)
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        ClearFilters()
    End Sub

    Private Sub cmbreporttype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbreporttype.SelectedIndexChanged
        pnlsales.Visible = (cmbreporttype.SelectedIndex = 0)
        pnlinventory.Visible = Not pnlsales.Visible
    End Sub

    Private Sub cmbperiod_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbperiod.SelectedIndexChanged
        ApplyPeriod()
    End Sub

    ' Puts the dates of the chosen period in the two date boxes.
    Private Sub ApplyPeriod()
        Dim today As Date = Date.Today
        Dim month As New Date(today.Year, today.Month, 1)
        Dim first As Date? = Nothing
        Dim last As Date? = Nothing

        Select Case cmbperiod.Text
            Case "Chosen dates"
                Exit Sub
            Case "Today"
                first = today
                last = today
            Case "This week"
                first = today.AddDays(-((CInt(today.DayOfWeek) + 6) Mod 7))   ' from Monday
                last = today
            Case "This month"
                first = month
                last = today
            Case "Last month"
                first = month.AddMonths(-1)
                last = month.AddDays(-1)
            Case "This year"
                first = New Date(today.Year, 1, 1)
                last = today
        End Select

        settingDates = True
        dtpfrom.Value = first
        dtpto.Value = last
        dtpfrom.ErrorText = ""
        dtpto.ErrorText = ""
        settingDates = False
    End Sub

    Private Sub Dates_ValueChanged(sender As Object, e As EventArgs) Handles dtpfrom.ValueChanged, dtpto.ValueChanged
        If Not settingDates Then cmbperiod.SelectedItem = "Chosen dates"
    End Sub

    Private Sub btngenerate_Click(sender As Object, e As EventArgs) Handles btngenerate.Click
        Try
            Cursor = Cursors.WaitCursor
            If cmbreporttype.SelectedIndex = 0 Then MakeSalesReport() Else MakeInventoryReport()
        Catch ex As Exception
            MsgBox("The report could not be made: " & ex.Message, MsgBoxStyle.Critical, "Report")
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub MakeSalesReport()
        dtpfrom.ErrorText = ""
        dtpto.ErrorText = ""
        ' An empty date means no limit on that side; one that cannot be read says so itself.
        If Not dtpfrom.IsValid Then dtpfrom.Focus() : Exit Sub
        If Not dtpto.IsValid Then dtpto.Focus() : Exit Sub
        If dtpfrom.Value.HasValue AndAlso dtpto.Value.HasValue AndAlso dtpto.Value.Value < dtpfrom.Value.Value Then
            dtpto.Refuse("Cannot be before the From date")
            Exit Sub
        End If

        Dim rows As DataTable = SalesReportRows(dtpfrom.Value, dtpto.Value, ChosenId(cmbcustomer), Chosen(cmbordertype), Chosen(cmbpayment), ChosenId(cmbstaff))
        Dim filters As String = PeriodText(dtpfrom.Value, dtpto.Value) &
            Named("Customer", Chosen(cmbcustomer)) & Named("Order type", Chosen(cmbordertype)) &
            Named("Payment", Chosen(cmbpayment)) & Named("Processed by", Chosen(cmbstaff))
        ShowReport(New RPTSales(), rows, filters, "Generate Sales Report")
    End Sub

    Private Sub MakeInventoryReport()
        Dim stock As String = {"", "low", "out"}(Math.Max(0, cmbstock.SelectedIndex))
        Dim rows As DataTable = InventoryReportRows(ChosenId(cmbcategory), stock, Chosen(cmbstatus))
        Dim filters As String = If(cmbcategory.SelectedIndex > 0, "Category: " & cmbcategory.Text, "All categories") &
            Named("Stock", Chosen(cmbstock)) & Named("Status", Chosen(cmbstatus))
        ShowReport(New RPTInventory(), rows, filters, "Generate Inventory Report")
    End Sub

    ' One filter as it is printed under the report's title, or "" when it is not used.
    Private Function Named(label As String, value As String) As String
        Return If(value = "", "", "  |  " & label & ": " & value)
    End Function

    Private Sub ShowReport(report As ReportDocument, rows As DataTable, filters As String, action As String)
        If rows Is Nothing OrElse rows.Rows.Count = 0 Then
            report.Dispose()
            If rows IsNot Nothing Then MsgBox("Nothing matches these filters.", MsgBoxStyle.Information, "Report")
            Exit Sub
        End If

        report.SetDataSource(rows)
        ' The text is a Crystal formula, where a quote is written twice.
        report.DataDefinition.FormulaFields("Filters").Text = "'" & filters.Replace("'", "''") & "'"
        crViewer.ReportSource = report
        crViewer.Zoom(1)   ' the width of the page

        ' Crystal only allows so many open reports at a time.
        current.Close()
        current.Dispose()
        current = report

        LogActivity("Report", action, 0)
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
    End Sub
End Class
