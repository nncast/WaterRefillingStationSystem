Imports Sash.UI.Controls

Public Class DlgAddUnits

    Private Sub DlgAddUnits_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClearErrors(Me)
        ' The dialog is reused, so don't show the unit typed last time.
        txtunittype.Text = ""
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim unitType As String = txtunittype.Text.Trim()

        ' Validate input
        If Not SashField.AllFilled(txtunittype) Then Exit Sub

        ' Check if unit type already exists
        If CInt(GetValue("SELECT COUNT(*) FROM tblproductunit WHERE unittype = @u", P("@u", unitType))) > 0 Then
            txtunittype.Refuse("This unit already exists")
            Exit Sub
        End If

        ' Insert into database
        If Not SetQuery("INSERT INTO tblproductunit (unittype) VALUES (@u)", P("@u", unitType)) Then Exit Sub
        LogActivity("Units", "Added unit: " & unitType, GetLastInsertedID())

        ' Success message
        Toast.Notify("Unit added successfully.")

        ' Close dialog with OK result
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
End Class
