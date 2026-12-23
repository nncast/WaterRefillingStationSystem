' The rows and the wording of the reports. The templates in ReportDocument only do
' the layout: the column names here are the field names they were designed with.
Module ReportLogic

    ' Sales that match the filters. Nothing, 0 or "" leaves a filter out.
    ' Cancelled orders are not sales, so they are never in it.
    Public Function SalesReportRows(fromDay As Date?, toDay As Date?, custId As Integer, orderType As String, payment As String, staffId As Integer) As DataTable
        Dim params As New List(Of MySqlParameter)
        Dim sql As String =
            "SELECT s.saleid AS `Sale ID`, DATE_FORMAT(s.saledate, '%Y-%m') AS `Month`, DATE(s.saledate) AS `Date`, " &
            "c.fullname AS `Customer Name`, o.ordertype AS `Order Type`, s.totalamount AS `Total Amount`, " &
            "IFNULL(p.paid, 0) AS `Total Paid`, s.totalamount - IFNULL(p.paid, 0) AS `Balance Due`, " &
            "s.paymentstatus AS `Payment Status`, CONCAT(u.fname, ' ', u.lname) AS `Processed By` " &
            "FROM tblsales s " &
            "JOIN tblorders o ON o.orderid = s.orderid " &
            "JOIN tblcustomers c ON c.custid = s.custid " &
            "JOIN tblusers u ON u.userid = s.userid " &
            "LEFT JOIN (SELECT saleid, SUM(amountpaid) AS paid FROM tblpayments GROUP BY saleid) p ON p.saleid = s.saleid " &
            "WHERE o.status <> 'Cancelled'"

        If fromDay.HasValue Then
            sql &= " AND s.saledate >= @from"
            params.Add(P("@from", fromDay.Value.Date))
        End If
        If toDay.HasValue Then
            ' Up to the end of that day.
            sql &= " AND s.saledate < @until"
            params.Add(P("@until", toDay.Value.Date.AddDays(1)))
        End If
        If custId > 0 Then
            sql &= " AND s.custid = @cust"
            params.Add(P("@cust", custId))
        End If
        If orderType <> "" Then
            sql &= " AND o.ordertype = @type"
            params.Add(P("@type", orderType))
        End If
        If payment <> "" Then
            sql &= " AND s.paymentstatus = @payment"
            params.Add(P("@payment", payment))
        End If
        If staffId > 0 Then
            sql &= " AND s.userid = @staff"
            params.Add(P("@staff", staffId))
        End If

        Return ReportRows(sql & " ORDER BY s.saledate, s.saleid", params)
    End Function

    ' Products that match the filters. stock is "", "low" (at or under the reorder
    ' level, the same rule as the Inventory page) or "out".
    Public Function InventoryReportRows(categoryId As Integer, stock As String, status As String) As DataTable
        Dim params As New List(Of MySqlParameter)
        Dim sql As String =
            "SELECT p.productid AS `Product ID`, p.name AS `Product Name`, c.name AS `Category`, u.unittype AS `Unit Type`, " &
            "p.unitprice AS `Unit Price`, p.stockqty AS `Qty In Stock`, p.reorderlevel AS `Reorder Level`, " &
            "p.unitprice * p.stockqty AS `Inventory Value`, p.status AS `Status` " &
            "FROM tblproducts p " &
            "LEFT JOIN tblproductcategories c ON c.categoryid = p.categoryid " &
            "LEFT JOIN tblproductunit u ON u.unitid = p.unitid " &
            "WHERE 1 = 1"

        If categoryId > 0 Then
            sql &= " AND p.categoryid = @category"
            params.Add(P("@category", categoryId))
        End If
        If stock = "low" Then sql &= " AND p.stockqty <= p.reorderlevel"
        If stock = "out" Then sql &= " AND p.stockqty <= 0"
        If status <> "" Then
            sql &= " AND p.status = @status"
            params.Add(P("@status", status))
        End If

        Return ReportRows(sql & " ORDER BY p.name, p.productid", params)
    End Function

    ' Nothing when the query failed; GetQuery has already said why.
    Private Function ReportRows(sql As String, params As List(Of MySqlParameter)) As DataTable
        GetQuery(sql, "reportrows", params.ToArray())
        Dim rows As DataTable = ds.Tables("reportrows")
        ds.Tables.Remove(rows)
        If rows.Columns.Count = 0 Then Return Nothing
        rows.TableName = "Command"   ' the table name in the templates
        Return rows
    End Function

    ' The dates of a report in words.
    Public Function PeriodText(fromDay As Date?, toDay As Date?) As String
        Const day As String = "MMMM d, yyyy"
        If fromDay.HasValue AndAlso toDay.HasValue Then
            If fromDay.Value = toDay.Value Then Return fromDay.Value.ToString(day)
            Return fromDay.Value.ToString(day) & " to " & toDay.Value.ToString(day)
        End If
        If fromDay.HasValue Then Return "From " & fromDay.Value.ToString(day)
        If toDay.HasValue Then Return "Until " & toDay.Value.ToString(day)
        Return "All dates"
    End Function

End Module
