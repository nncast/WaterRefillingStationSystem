Imports Sash.UI.Controls

Module Globals
    Public UserID As Integer = 0
    Public UserName As String
    Public UserRole As String

    ' Writes an entry to the activity log. Inside a transaction a failure is
    ' thrown so the whole operation rolls back; otherwise it is only shown.
    Public Sub LogActivity(moduleName As String, action As String, recordID As Integer)
        ' Column sizes: module varchar(100), action varchar(50).
        Dim moduleText As String = Truncate(moduleName, 100)
        Dim actionText As String = Truncate(action, 50)
        Const sql As String = "INSERT INTO tblactivitylogs (userid, module, action, recordid) VALUES (@u, @m, @a, @r)"

        If InTransaction() Then
            Execute(sql, P("@u", UserID), P("@m", moduleText), P("@a", actionText), P("@r", recordID))
        Else
            SetQuery(sql, P("@u", UserID), P("@m", moduleText), P("@a", actionText), P("@r", recordID))
        End If
    End Sub

    ' What was typed, as 0000-000-0000 whether or not the dashes were typed, or ""
    ' when it is not an 11-digit mobile number.
    Public Function PhoneNumber(typed As String) As String
        Dim digits As String = typed.Replace("-", "").Replace(" ", "")
        If Not digits Like "09#########" Then Return ""
        Return digits.Substring(0, 4) & "-" & digits.Substring(4, 3) & "-" & digits.Substring(7)
    End Function

    ' Wipes the notes under every box. Some dialogs are kept and shown again, and
    ' would open with the last visit's notes still on them.
    Public Sub ClearErrors(parent As Control)
        For Each child As Control In parent.Controls
            Dim field As SashField = TryCast(child, SashField)
            If field IsNot Nothing Then field.ErrorText = "" Else ClearErrors(child)
        Next
    End Sub

    ' Sets the date box of the Sales page to today. Nothing later can be entered.
    Public Sub StartSaleDate(box As SashDateBox)
        box.MinDate = New Date(2000, 1, 1)
        box.MaxDate = Date.Today
        box.Value = Date.Today
        box.ErrorText = ""
    End Sub

    ' For a page left open past midnight. A box still on the day it started with was
    ' not set by anyone, so it moves on to today; a day the user chose stays.
    Public Sub RefreshSaleDate(box As SashDateBox)
        If Not box.MaxDate.HasValue OrElse box.MaxDate.Value = Date.Today Then Exit Sub
        If box.Value.HasValue AndAlso box.Value.Value = box.MaxDate.Value Then
            StartSaleDate(box)
        Else
            box.MaxDate = Date.Today
        End If
    End Sub

    Public Function Truncate(text As String, maxLength As Integer) As String
        If text Is Nothing Then Return ""
        Return If(text.Length > maxLength, text.Substring(0, maxLength), text)
    End Function

    ' Ends the session: records the logout time and forgets the user.
    Public Sub LogOut()
        If UserID <> 0 Then
            SetQuery("UPDATE tblloginlogs SET logouttime = NOW() WHERE userid = @u ORDER BY logid DESC LIMIT 1", P("@u", UserID))
        End If

        UserID = 0
        UserName = Nothing
        UserRole = Nothing
    End Sub

    ' Marks which sidebar item is open: a tinted pill behind it, with the
    ' caption in the strong blue the rest of the app uses for headings. The
    ' tint is light enough that RoyalBlue text on it only reached 4.35:1, so
    ' the open caption is MidnightBlue (13.3:1) instead.
    Private ReadOnly navOpenFill As Color = Color.FromArgb(237, 243, 254)
    Private ReadOnly navOpenText As Color = Color.MidnightBlue
    Private ReadOnly navRestFill As Color = Color.White
    Private ReadOnly navRestText As Color = Color.MidnightBlue

    ' The nav items an admin sidebar holds, and the ones an employee sidebar
    ' holds. Names, not controls: they are looked up on the sidebar the
    ' clicked item belongs to, so the window that was clicked is the one that
    ' updates. Reading them off the default form instance, as this used to,
    ' left a second window still showing Home as the open section.
    Private ReadOnly navItemsA As String() = {
        "lblhome", "lblsales", "lblorders", "lblinventory", "lbldelivery",
        "lblcustomers", "lblemployee", "lbllogs", "lblreport"
    }

    Private ReadOnly navItemsE As String() = {
        "lblhome", "lblsales", "lblorders", "lblinventory", "lbldelivery",
        "lblcustomers"
    }

    Private Sub NavClicked(lbl As Label, names As String())
        Dim sidebar As Control = lbl.Parent
        If sidebar Is Nothing Then Return

        For Each name As String In names
            Dim found As Control() = sidebar.Controls.Find(name, False)
            If found.Length = 0 Then Continue For
            Dim item As Label = TryCast(found(0), Label)
            If item Is Nothing Then Continue For

            Dim isOpen As Boolean = item Is lbl
            item.BackColor = If(isOpen, navOpenFill, navRestFill)
            item.ForeColor = If(isOpen, navOpenText, navRestText)
        Next
    End Sub

    Public Sub labelclickedA(lbl As Label)
        NavClicked(lbl, navItemsA)
    End Sub

    Public Sub labelclickedE(lbl As Label)
        NavClicked(lbl, navItemsE)
    End Sub
End Module
