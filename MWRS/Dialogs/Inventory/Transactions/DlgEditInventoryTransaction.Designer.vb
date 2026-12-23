<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgEditInventoryTransaction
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
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.btnupdate = New Sash.UI.Controls.SashButton()
        Me.txtremarks = New Sash.UI.Controls.SashTextBox()
        Me.cmbtranstype = New Sash.UI.Controls.SashComboBox()
        Me.cmbproduct = New Sash.UI.Controls.SashComboBox()
        Me.dtptransdate = New Sash.UI.Controls.SashDateBox()
        Me.nudqty = New Sash.UI.Controls.SashNumberBox()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btncancel, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.btnupdate, 0, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(149, 426)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(219, 52)
        Me.TableLayoutPanel1.TabIndex = 5
        '
        'btncancel
        '
        Me.btncancel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.Location = New System.Drawing.Point(114, 6)
        Me.btncancel.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(100, 40)
        Me.btncancel.TabIndex = 1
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
        Me.btnupdate.TabIndex = 0
        Me.btnupdate.Text = "Update"
        '
        'txtremarks
        '
        Me.txtremarks.LabelText = "Remarks"
        Me.txtremarks.Location = New System.Drawing.Point(23, 272)
        Me.txtremarks.Multiline = True
        Me.txtremarks.Name = "txtremarks"
        Me.txtremarks.Size = New System.Drawing.Size(340, 140)
        Me.txtremarks.TabIndex = 4
        '
        'cmbtranstype
        '
        Me.cmbtranstype.Items.AddRange(New Object() {"Stock In" & Global.Microsoft.VisualBasic.ChrW(9), "Stock Out"})
        Me.cmbtranstype.LabelText = "Transaction type"
        Me.cmbtranstype.Location = New System.Drawing.Point(23, 100)
        Me.cmbtranstype.Name = "cmbtranstype"
        Me.cmbtranstype.Size = New System.Drawing.Size(165, 81)
        Me.cmbtranstype.TabIndex = 1
        '
        'cmbproduct
        '
        Me.cmbproduct.LabelText = "Product"
        Me.cmbproduct.Location = New System.Drawing.Point(23, 14)
        Me.cmbproduct.Name = "cmbproduct"
        Me.cmbproduct.Size = New System.Drawing.Size(340, 81)
        Me.cmbproduct.TabIndex = 0
        '
        'dtptransdate
        '
        Me.dtptransdate.Format = "yyyy-MM-dd"
        Me.dtptransdate.LabelText = "Transaction date"
        Me.dtptransdate.Location = New System.Drawing.Point(23, 186)
        Me.dtptransdate.Name = "dtptransdate"
        Me.dtptransdate.Size = New System.Drawing.Size(340, 81)
        Me.dtptransdate.TabIndex = 3
        '
        'nudqty
        '
        Me.nudqty.LabelText = "Quantity"
        Me.nudqty.Location = New System.Drawing.Point(198, 100)
        Me.nudqty.Name = "nudqty"
        Me.nudqty.Size = New System.Drawing.Size(165, 81)
        Me.nudqty.TabIndex = 2
        '
        'DlgEditInventoryTransaction
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(382, 493)
        Me.Controls.Add(Me.nudqty)
        Me.Controls.Add(Me.dtptransdate)
        Me.Controls.Add(Me.txtremarks)
        Me.Controls.Add(Me.cmbtranstype)
        Me.Controls.Add(Me.cmbproduct)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgEditInventoryTransaction"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "DlgEditInventoryTransaction"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents btnupdate As Sash.UI.Controls.SashButton
    Friend WithEvents txtremarks As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbtranstype As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbproduct As Sash.UI.Controls.SashComboBox
    Friend WithEvents dtptransdate As Sash.UI.Controls.SashDateBox
    Friend WithEvents nudqty As Sash.UI.Controls.SashNumberBox

End Class
