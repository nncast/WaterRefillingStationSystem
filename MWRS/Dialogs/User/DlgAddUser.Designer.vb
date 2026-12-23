<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgAddUser
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.txtlname = New Sash.UI.Controls.SashTextBox()
        Me.txtfname = New Sash.UI.Controls.SashTextBox()
        Me.cmbrole = New Sash.UI.Controls.SashComboBox()
        Me.txtusername = New Sash.UI.Controls.SashTextBox()
        Me.txtpassword = New Sash.UI.Controls.SashTextBox()
        Me.cmbstatus = New Sash.UI.Controls.SashComboBox()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnsave, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btncancel, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(149, 386)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(219, 52)
        Me.TableLayoutPanel1.TabIndex = 6
        '
        'btnsave
        '
        Me.btnsave.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnsave.Location = New System.Drawing.Point(5, 6)
        Me.btnsave.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(99, 40)
        Me.btnsave.TabIndex = 6
        Me.btnsave.Text = "Save"
        '
        'btncancel
        '
        Me.btncancel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.Location = New System.Drawing.Point(114, 6)
        Me.btncancel.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(100, 40)
        Me.btncancel.TabIndex = 7
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'txtlname
        '
        Me.txtlname.LabelText = "Last name"
        Me.txtlname.Location = New System.Drawing.Point(198, 14)
        Me.txtlname.MaxLength = 50
        Me.txtlname.Name = "txtlname"
        Me.txtlname.Size = New System.Drawing.Size(165, 81)
        Me.txtlname.TabIndex = 1
        '
        'txtfname
        '
        Me.txtfname.LabelText = "First name"
        Me.txtfname.Location = New System.Drawing.Point(23, 14)
        Me.txtfname.MaxLength = 50
        Me.txtfname.Name = "txtfname"
        Me.txtfname.Size = New System.Drawing.Size(165, 81)
        Me.txtfname.TabIndex = 0
        '
        'cmbrole
        '
        Me.cmbrole.Items.AddRange(New Object() {"Admin", "Employee"})
        Me.cmbrole.LabelText = "Role"
        Me.cmbrole.Location = New System.Drawing.Point(23, 272)
        Me.cmbrole.Name = "cmbrole"
        Me.cmbrole.Size = New System.Drawing.Size(165, 81)
        Me.cmbrole.TabIndex = 4
        '
        'txtusername
        '
        Me.txtusername.LabelText = "Username"
        Me.txtusername.Location = New System.Drawing.Point(23, 100)
        Me.txtusername.MaxLength = 50
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(340, 81)
        Me.txtusername.TabIndex = 2
        '
        'txtpassword
        '
        Me.txtpassword.LabelText = "Password"
        Me.txtpassword.Location = New System.Drawing.Point(23, 186)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(340, 81)
        Me.txtpassword.TabIndex = 3
        Me.txtpassword.UseSystemPasswordChar = True
        '
        'cmbstatus
        '
        Me.cmbstatus.Items.AddRange(New Object() {"Admin", "Employee"})
        Me.cmbstatus.LabelText = "Status"
        Me.cmbstatus.Location = New System.Drawing.Point(198, 272)
        Me.cmbstatus.Name = "cmbstatus"
        Me.cmbstatus.Size = New System.Drawing.Size(165, 81)
        Me.cmbstatus.TabIndex = 5
        '
        'DlgAddUser
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(382, 453)
        Me.Controls.Add(Me.cmbstatus)
        Me.Controls.Add(Me.txtpassword)
        Me.Controls.Add(Me.txtusername)
        Me.Controls.Add(Me.cmbrole)
        Me.Controls.Add(Me.txtlname)
        Me.Controls.Add(Me.txtfname)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgAddUser"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Add User"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents txtlname As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtfname As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbrole As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtusername As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtpassword As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbstatus As Sash.UI.Controls.SashComboBox

End Class
