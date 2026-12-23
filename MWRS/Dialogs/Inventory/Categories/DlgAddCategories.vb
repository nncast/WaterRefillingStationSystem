Imports Sash.UI.Controls

Public Class DlgAddCategories
    Private Sub btnsave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsave.Click
        Dim categoryName As String = txtcategoryname.Text.Trim()

        If Not SashField.AllFilled(txtcategoryname) Then Exit Sub

        ' Check if category already exists
        If CInt(GetValue("SELECT COUNT(*) FROM tblproductcategories WHERE name = @n", P("@n", categoryName))) > 0 Then
            txtcategoryname.Refuse("This category already exists")
            Exit Sub
        End If

        ' Insert new category
        If Not SetQuery("INSERT INTO tblproductcategories (name) VALUES (@n)", P("@n", categoryName)) Then Exit Sub

        LogActivity("Categories", "Add Category", GetLastInsertedID())
        Toast.Notify("Category added successfully.")

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btncancel.Click
        If MsgBox("Discard changes?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End If
    End Sub
End Class
