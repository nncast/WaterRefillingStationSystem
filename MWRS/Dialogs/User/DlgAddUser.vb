Imports Sash.UI.Controls

Public Class DlgAddUser

    Private Sub DlgAddUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClearErrors(Me)
        txtpassword.HintText = "At least " & MinPasswordLength & " characters"
        LoadComboboxes()
        Clear()
    End Sub

    Private Sub btnsave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Dim fname As String = txtfname.Text.Trim()
        Dim lname As String = txtlname.Text.Trim()
        Dim username As String = txtusername.Text.Trim()
        Dim password As String = txtpassword.Text.Trim()

        ' Basic validation
        If Not SashField.AllFilled(txtfname, txtlname, txtusername, txtpassword, cmbrole, cmbstatus) Then Exit Sub

        If password.Length < MinPasswordLength Then
            txtpassword.Refuse("Use at least " & MinPasswordLength & " characters")
            Exit Sub
        End If

        ' Check if username already exists
        If CInt(GetValue("SELECT COUNT(*) FROM tblusers WHERE username = @u", P("@u", username))) > 0 Then
            txtusername.Refuse("This username is taken")
            Exit Sub
        End If

        ' Only a salted hash of the password is stored.
        If Not SetQuery("INSERT INTO tblusers (fname, lname, username, password, role, status) VALUES (@f, @l, @u, @p, @r, @s)",
                        P("@f", fname), P("@l", lname), P("@u", username), P("@p", HashPassword(password)),
                        P("@r", cmbrole.Text), P("@s", cmbstatus.Text)) Then Exit Sub

        ' --- Log Activity ---
        LogActivity("User", "Add user", GetLastInsertedID())
        Toast.Notify("New user added successfully.")

        ' Close dialog
        Me.DialogResult = DialogResult.OK
        clear()
        Me.Close()
    End Sub

    Private Sub btncancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        clear()
        Me.Close()
    End Sub

    Private Sub LoadComboboxes()
        ' Populate role options
        cmbrole.Items.Clear()
        cmbrole.Items.AddRange(New String() {"Admin", "Employee"})

        ' Populate status options
        cmbstatus.Items.Clear()
        cmbstatus.Items.AddRange(New String() {"Active", "Inactive"})
    End Sub

    Private Sub Clear()
        txtfname.Text = ""
        txtlname.Text = ""
        txtpassword.Text = ""
        txtusername.Text = ""

        ' New accounts start as active employees; Admin has to be chosen on purpose.
        cmbrole.SelectedItem = "Employee"
        cmbstatus.SelectedItem = "Active"
    End Sub
End Class
