<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgReportFilter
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
        Me.cbPeriodType = New Sash.UI.Controls.SashComboBox()
        Me.dtFrom = New Sash.UI.Controls.SashDateBox()
        Me.dtto = New Sash.UI.Controls.SashDateBox()
        Me.cbCustomer = New Sash.UI.Controls.SashComboBox()
        Me.cbProduct = New Sash.UI.Controls.SashComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbEmployee = New Sash.UI.Controls.SashComboBox()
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
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(255, 491)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52.0!))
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
        Me.btnsave.TabIndex = 5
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
        Me.btncancel.TabIndex = 6
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'cbPeriodType
        '
        Me.cbPeriodType.LabelText = "Period type"
        Me.cbPeriodType.Location = New System.Drawing.Point(22, 40)
        Me.cbPeriodType.Name = "cbPeriodType"
        Me.cbPeriodType.Size = New System.Drawing.Size(444, 81)
        Me.cbPeriodType.TabIndex = 0
        '
        'dtFrom
        '
        Me.dtFrom.Format = "yyyy-MM-dd"
        Me.dtFrom.LabelText = "From"
        Me.dtFrom.Location = New System.Drawing.Point(22, 126)
        Me.dtFrom.Name = "dtFrom"
        Me.dtFrom.Size = New System.Drawing.Size(217, 81)
        Me.dtFrom.TabIndex = 1
        '
        'dtto
        '
        Me.dtto.Format = "yyyy-MM-dd"
        Me.dtto.LabelText = "To"
        Me.dtto.Location = New System.Drawing.Point(249, 126)
        Me.dtto.Name = "dtto"
        Me.dtto.Size = New System.Drawing.Size(217, 81)
        Me.dtto.TabIndex = 2
        '
        'cbCustomer
        '
        Me.cbCustomer.LabelText = "Customer"
        Me.cbCustomer.Location = New System.Drawing.Point(22, 212)
        Me.cbCustomer.Name = "cbCustomer"
        Me.cbCustomer.Size = New System.Drawing.Size(444, 81)
        Me.cbCustomer.TabIndex = 3
        '
        'cbProduct
        '
        Me.cbProduct.LabelText = "Product"
        Me.cbProduct.Location = New System.Drawing.Point(22, 384)
        Me.cbProduct.Name = "cbProduct"
        Me.cbProduct.Size = New System.Drawing.Size(444, 81)
        Me.cbProduct.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label3.Location = New System.Drawing.Point(213, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 28)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Filter"
        '
        'cbEmployee
        '
        Me.cbEmployee.LabelText = "Employee"
        Me.cbEmployee.Location = New System.Drawing.Point(22, 298)
        Me.cbEmployee.Name = "cbEmployee"
        Me.cbEmployee.Size = New System.Drawing.Size(444, 81)
        Me.cbEmployee.TabIndex = 4
        '
        'DlgReportFilter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(488, 558)
        Me.AcceptButton = Me.btnsave
        Me.CancelButton = Me.btncancel
        Me.Controls.Add(Me.cbEmployee)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cbProduct)
        Me.Controls.Add(Me.cbCustomer)
        Me.Controls.Add(Me.dtto)
        Me.Controls.Add(Me.dtFrom)
        Me.Controls.Add(Me.cbPeriodType)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgReportFilter"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "DlgReportFilter"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents cbPeriodType As Sash.UI.Controls.SashComboBox
    Friend WithEvents dtFrom As Sash.UI.Controls.SashDateBox
    Friend WithEvents dtto As Sash.UI.Controls.SashDateBox
    Friend WithEvents cbCustomer As Sash.UI.Controls.SashComboBox
    Friend WithEvents cbProduct As Sash.UI.Controls.SashComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbEmployee As Sash.UI.Controls.SashComboBox

End Class
