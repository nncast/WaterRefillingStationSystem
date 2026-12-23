<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class A9_Report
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
        Me.cmbreporttype = New Sash.UI.Controls.SashComboBox()
        Me.pnlsales = New System.Windows.Forms.Panel()
        Me.pnlinventory = New System.Windows.Forms.Panel()
        Me.cmbperiod = New Sash.UI.Controls.SashComboBox()
        Me.dtpfrom = New Sash.UI.Controls.SashDateBox()
        Me.dtpto = New Sash.UI.Controls.SashDateBox()
        Me.cmbcustomer = New Sash.UI.Controls.SashComboBox()
        Me.cmbordertype = New Sash.UI.Controls.SashComboBox()
        Me.cmbpayment = New Sash.UI.Controls.SashComboBox()
        Me.cmbstaff = New Sash.UI.Controls.SashComboBox()
        Me.cmbcategory = New Sash.UI.Controls.SashComboBox()
        Me.cmbstock = New Sash.UI.Controls.SashComboBox()
        Me.cmbstatus = New Sash.UI.Controls.SashComboBox()
        Me.btngenerate = New Sash.UI.Controls.SashButton()
        Me.btnclear = New Sash.UI.Controls.SashButton()
        Me.crViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlsales.SuspendLayout()
        Me.pnlinventory.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmbreporttype
        '
        Me.cmbreporttype.LabelText = "Report type"
        Me.cmbreporttype.Location = New System.Drawing.Point(8, 4)
        Me.cmbreporttype.Name = "cmbreporttype"
        Me.cmbreporttype.Size = New System.Drawing.Size(262, 81)
        Me.cmbreporttype.TabIndex = 0
        '
        'pnlsales
        '
        Me.pnlsales.Controls.Add(Me.cmbperiod)
        Me.pnlsales.Controls.Add(Me.dtpfrom)
        Me.pnlsales.Controls.Add(Me.dtpto)
        Me.pnlsales.Controls.Add(Me.cmbcustomer)
        Me.pnlsales.Controls.Add(Me.cmbordertype)
        Me.pnlsales.Controls.Add(Me.cmbpayment)
        Me.pnlsales.Controls.Add(Me.cmbstaff)
        Me.pnlsales.Location = New System.Drawing.Point(8, 85)
        Me.pnlsales.Name = "pnlsales"
        Me.pnlsales.Size = New System.Drawing.Size(264, 486)
        Me.pnlsales.TabIndex = 1
        '
        'cmbperiod
        '
        Me.cmbperiod.LabelText = "Period"
        Me.cmbperiod.Location = New System.Drawing.Point(0, 0)
        Me.cmbperiod.Name = "cmbperiod"
        Me.cmbperiod.Size = New System.Drawing.Size(262, 81)
        Me.cmbperiod.TabIndex = 0
        '
        'dtpfrom
        '
        Me.dtpfrom.Format = "yyyy-MM-dd"
        Me.dtpfrom.LabelText = "From"
        Me.dtpfrom.Location = New System.Drawing.Point(0, 81)
        Me.dtpfrom.Name = "dtpfrom"
        Me.dtpfrom.Size = New System.Drawing.Size(262, 81)
        Me.dtpfrom.TabIndex = 1
        '
        'dtpto
        '
        Me.dtpto.Format = "yyyy-MM-dd"
        Me.dtpto.LabelText = "To"
        Me.dtpto.Location = New System.Drawing.Point(0, 162)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(262, 81)
        Me.dtpto.TabIndex = 2
        '
        'cmbcustomer
        '
        Me.cmbcustomer.LabelText = "Customer"
        Me.cmbcustomer.Location = New System.Drawing.Point(0, 243)
        Me.cmbcustomer.Name = "cmbcustomer"
        Me.cmbcustomer.Size = New System.Drawing.Size(262, 81)
        Me.cmbcustomer.TabIndex = 3
        '
        'cmbordertype
        '
        Me.cmbordertype.LabelText = "Order type"
        Me.cmbordertype.Location = New System.Drawing.Point(0, 324)
        Me.cmbordertype.Name = "cmbordertype"
        Me.cmbordertype.Size = New System.Drawing.Size(127, 81)
        Me.cmbordertype.TabIndex = 4
        '
        'cmbpayment
        '
        Me.cmbpayment.LabelText = "Payment"
        Me.cmbpayment.Location = New System.Drawing.Point(135, 324)
        Me.cmbpayment.Name = "cmbpayment"
        Me.cmbpayment.Size = New System.Drawing.Size(127, 81)
        Me.cmbpayment.TabIndex = 5
        '
        'cmbstaff
        '
        Me.cmbstaff.LabelText = "Processed by"
        Me.cmbstaff.Location = New System.Drawing.Point(0, 405)
        Me.cmbstaff.Name = "cmbstaff"
        Me.cmbstaff.Size = New System.Drawing.Size(262, 81)
        Me.cmbstaff.TabIndex = 6
        '
        'pnlinventory
        '
        Me.pnlinventory.Controls.Add(Me.cmbcategory)
        Me.pnlinventory.Controls.Add(Me.cmbstock)
        Me.pnlinventory.Controls.Add(Me.cmbstatus)
        Me.pnlinventory.Location = New System.Drawing.Point(8, 85)
        Me.pnlinventory.Name = "pnlinventory"
        Me.pnlinventory.Size = New System.Drawing.Size(264, 486)
        Me.pnlinventory.TabIndex = 2
        '
        'cmbcategory
        '
        Me.cmbcategory.LabelText = "Category"
        Me.cmbcategory.Location = New System.Drawing.Point(0, 0)
        Me.cmbcategory.Name = "cmbcategory"
        Me.cmbcategory.Size = New System.Drawing.Size(262, 81)
        Me.cmbcategory.TabIndex = 0
        '
        'cmbstock
        '
        Me.cmbstock.LabelText = "Stock"
        Me.cmbstock.Location = New System.Drawing.Point(0, 81)
        Me.cmbstock.Name = "cmbstock"
        Me.cmbstock.Size = New System.Drawing.Size(262, 81)
        Me.cmbstock.TabIndex = 1
        '
        'cmbstatus
        '
        Me.cmbstatus.LabelText = "Status"
        Me.cmbstatus.Location = New System.Drawing.Point(0, 162)
        Me.cmbstatus.Name = "cmbstatus"
        Me.cmbstatus.Size = New System.Drawing.Size(262, 81)
        Me.cmbstatus.TabIndex = 2
        '
        'btnclear
        '
        Me.btnclear.Location = New System.Drawing.Point(0, 612)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(118, 42)
        Me.btnclear.TabIndex = 9
        Me.btnclear.Text = "Clear"
        Me.btnclear.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btngenerate
        '
        Me.btngenerate.Location = New System.Drawing.Point(126, 612)
        Me.btngenerate.Name = "btngenerate"
        Me.btngenerate.Size = New System.Drawing.Size(181, 42)
        Me.btngenerate.TabIndex = 10
        Me.btngenerate.Text = "Generate"
        '
        'crViewer
        '
        Me.crViewer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.crViewer.ActiveViewIndex = -1
        Me.crViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.crViewer.Location = New System.Drawing.Point(327, 0)
        Me.crViewer.Name = "crViewer"
        Me.crViewer.Size = New System.Drawing.Size(798, 684)
        Me.crViewer.TabIndex = 11
        Me.crViewer.ShowParameterPanelButton = False
        Me.crViewer.ShowRefreshButton = False
        Me.crViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.ShapeContainer1)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(307, 600)
        Me.Panel1.TabIndex = 8
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.cmbreporttype)
        Me.Panel2.Controls.Add(Me.pnlsales)
        Me.Panel2.Controls.Add(Me.pnlinventory)
        Me.Panel2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(12, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(280, 574)
        Me.Panel2.TabIndex = 1
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(307, 600)
        Me.ShapeContainer1.TabIndex = 0
        Me.ShapeContainer1.TabStop = False
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BorderColor = System.Drawing.Color.LightSteelBlue
        Me.RectangleShape1.CornerRadius = 20
        Me.RectangleShape1.Enabled = False
        Me.RectangleShape1.FillColor = System.Drawing.Color.White
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(0, 0)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(306, 597)
        '
        'A9_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1125, 683)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.crViewer)
        Me.Controls.Add(Me.btngenerate)
        Me.Controls.Add(Me.btnclear)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "A9_Report"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Report"
        Me.Panel1.ResumeLayout(False)
        Me.pnlsales.ResumeLayout(False)
        Me.pnlinventory.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmbreporttype As Sash.UI.Controls.SashComboBox
    Friend WithEvents pnlsales As System.Windows.Forms.Panel
    Friend WithEvents pnlinventory As System.Windows.Forms.Panel
    Friend WithEvents cmbperiod As Sash.UI.Controls.SashComboBox
    Friend WithEvents dtpfrom As Sash.UI.Controls.SashDateBox
    Friend WithEvents dtpto As Sash.UI.Controls.SashDateBox
    Friend WithEvents cmbcustomer As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbordertype As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbpayment As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbstaff As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbcategory As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbstock As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbstatus As Sash.UI.Controls.SashComboBox
    Friend WithEvents btngenerate As Sash.UI.Controls.SashButton
    Friend WithEvents btnclear As Sash.UI.Controls.SashButton
    Friend WithEvents crViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
End Class
