Imports Sash.UI.Controls

Public Class DlgAddServices

    Private Sub DlgAddServices_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClearErrors(Me)
        ' Populate combo box for status
        cmbstatus.Items.Clear()
        cmbstatus.Items.AddRange(New String() {"Active", "Inactive"})
        cmbstatus.SelectedIndex = 0
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim name As String = txtservicename.Text.Trim()
        Dim price As Decimal

        ' --- Validation ---
        If Not SashField.AllFilled(txtservicename, txtprice, cmbstatus) Then Exit Sub

        If Not Decimal.TryParse(txtprice.Text.Trim(), price) OrElse price < 0 Then
            txtprice.Refuse("Enter a valid price")
            Exit Sub
        End If

        If CInt(GetValue("SELECT COUNT(*) FROM tblservices WHERE name = @n", P("@n", name))) > 0 Then
            txtservicename.Refuse("A service with this name already exists")
            Exit Sub
        End If

        ' --- Execute ---
        If Not SetQuery("INSERT INTO tblservices (name, price, status) VALUES (@n, @p, @s)",
                        P("@n", name), P("@p", price), P("@s", cmbstatus.SelectedItem.ToString())) Then Exit Sub

        LogActivity("Services", "Added new service: " & name, GetLastInsertedID())
        Toast.Notify("Service added successfully.")

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
