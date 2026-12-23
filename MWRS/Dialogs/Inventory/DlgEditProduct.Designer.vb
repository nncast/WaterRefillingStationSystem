<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgEditProduct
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
        Me.cmbstatus = New Sash.UI.Controls.SashComboBox()
        Me.nudreorderlevel = New Sash.UI.Controls.SashNumberBox()
        Me.cmbunit = New Sash.UI.Controls.SashComboBox()
        Me.txtprice = New Sash.UI.Controls.SashTextBox()
        Me.cmbcategory = New Sash.UI.Controls.SashComboBox()
        Me.txtproductname = New Sash.UI.Controls.SashTextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.btnupdate = New Sash.UI.Controls.SashButton()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmbstatus
        '
        Me.cmbstatus.Items.AddRange(New Object() {"pcs"})
        Me.cmbstatus.LabelText = "Status"
        Me.cmbstatus.Location = New System.Drawing.Point(23, 272)
        Me.cmbstatus.Name = "cmbstatus"
        Me.cmbstatus.Size = New System.Drawing.Size(165, 81)
        Me.cmbstatus.TabIndex = 5
        '
        'nudreorderlevel
        '
        Me.nudreorderlevel.LabelText = "Reorder level"
        Me.nudreorderlevel.Location = New System.Drawing.Point(198, 186)
        Me.nudreorderlevel.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudreorderlevel.Name = "nudreorderlevel"
        Me.nudreorderlevel.Size = New System.Drawing.Size(165, 81)
        Me.nudreorderlevel.TabIndex = 4
        Me.nudreorderlevel.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'cmbunit
        '
        Me.cmbunit.LabelText = "Unit"
        Me.cmbunit.Location = New System.Drawing.Point(23, 186)
        Me.cmbunit.Name = "cmbunit"
        Me.cmbunit.Size = New System.Drawing.Size(165, 81)
        Me.cmbunit.TabIndex = 3
        '
        'txtprice
        '
        Me.txtprice.LabelText = "Price"
        Me.txtprice.Location = New System.Drawing.Point(198, 100)
        Me.txtprice.Name = "txtprice"
        Me.txtprice.Size = New System.Drawing.Size(165, 81)
        Me.txtprice.TabIndex = 2
        '
        'cmbcategory
        '
        Me.cmbcategory.LabelText = "Category"
        Me.cmbcategory.Location = New System.Drawing.Point(23, 100)
        Me.cmbcategory.Name = "cmbcategory"
        Me.cmbcategory.Size = New System.Drawing.Size(165, 81)
        Me.cmbcategory.TabIndex = 1
        '
        'txtproductname
        '
        Me.txtproductname.LabelText = "Product name"
        Me.txtproductname.Location = New System.Drawing.Point(23, 14)
        Me.txtproductname.MaxLength = 100
        Me.txtproductname.Name = "txtproductname"
        Me.txtproductname.Size = New System.Drawing.Size(340, 81)
        Me.txtproductname.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btncancel, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnupdate, 0, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(149, 386)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(219, 52)
        Me.TableLayoutPanel1.TabIndex = 6
        '
        'btncancel
        '
        Me.btncancel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.Location = New System.Drawing.Point(114, 6)
        Me.btncancel.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(100, 40)
        Me.btncancel.TabIndex = 6
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnupdate.Location = New System.Drawing.Point(5, 6)
        Me.btnupdate.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(99, 40)
        Me.btnupdate.TabIndex = 5
        Me.btnupdate.Text = "Update"
        '
        'DlgEditProduct
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(382, 453)
        Me.Controls.Add(Me.cmbstatus)
        Me.Controls.Add(Me.nudreorderlevel)
        Me.Controls.Add(Me.cmbunit)
        Me.Controls.Add(Me.txtprice)
        Me.Controls.Add(Me.cmbcategory)
        Me.Controls.Add(Me.txtproductname)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgEditProduct"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Edit Product"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbstatus As Sash.UI.Controls.SashComboBox
    Friend WithEvents nudreorderlevel As Sash.UI.Controls.SashNumberBox
    Friend WithEvents cmbunit As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtprice As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbcategory As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtproductname As Sash.UI.Controls.SashTextBox
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnupdate As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton

End Class
