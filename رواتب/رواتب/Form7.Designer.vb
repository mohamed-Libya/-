<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        MenuStrip1 = New MenuStrip()
        ملفToolStripMenuItem = New ToolStripMenuItem()
        الموظفونToolStripMenuItem = New ToolStripMenuItem()
        الرواتبالشهريةToolStripMenuItem = New ToolStripMenuItem()
        الاستعلامToolStripMenuItem = New ToolStripMenuItem()
        التقاريرToolStripMenuItem = New ToolStripMenuItem()
        مساعدةToolStripMenuItem = New ToolStripMenuItem()
        Button1 = New Button()
        DateTimePicker1 = New DateTimePicker()
        Label1 = New Label()
        Button2 = New Button()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        MenuStrip1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Font = New Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, CByte(178))
        MenuStrip1.GripStyle = ToolStripGripStyle.Visible
        MenuStrip1.ImageScalingSize = New Size(24, 24)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ملفToolStripMenuItem, الموظفونToolStripMenuItem, الرواتبالشهريةToolStripMenuItem, الاستعلامToolStripMenuItem, التقاريرToolStripMenuItem, مساعدةToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.RightToLeft = RightToLeft.Yes
        MenuStrip1.Size = New Size(948, 29)
        MenuStrip1.TabIndex = 3
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ملفToolStripMenuItem
        ' 
        ملفToolStripMenuItem.Name = "ملفToolStripMenuItem"
        ملفToolStripMenuItem.Size = New Size(56, 28)
        ملفToolStripMenuItem.Text = "ملف"
        ' 
        ' الموظفونToolStripMenuItem
        ' 
        الموظفونToolStripMenuItem.Name = "الموظفونToolStripMenuItem"
        الموظفونToolStripMenuItem.Size = New Size(92, 28)
        الموظفونToolStripMenuItem.Text = "الموظفون"
        ' 
        ' الرواتبالشهريةToolStripMenuItem
        ' 
        الرواتبالشهريةToolStripMenuItem.Name = "الرواتبالشهريةToolStripMenuItem"
        الرواتبالشهريةToolStripMenuItem.Size = New Size(128, 28)
        الرواتبالشهريةToolStripMenuItem.Text = "الرواتب الشهرية"
        ' 
        ' الاستعلامToolStripMenuItem
        ' 
        الاستعلامToolStripMenuItem.Name = "الاستعلامToolStripMenuItem"
        الاستعلامToolStripMenuItem.Size = New Size(84, 28)
        الاستعلامToolStripMenuItem.Text = "الاستعلام"
        ' 
        ' التقاريرToolStripMenuItem
        ' 
        التقاريرToolStripMenuItem.Name = "التقاريرToolStripMenuItem"
        التقاريرToolStripMenuItem.Size = New Size(72, 28)
        التقاريرToolStripMenuItem.Text = "التقارير"
        ' 
        ' مساعدةToolStripMenuItem
        ' 
        مساعدةToolStripMenuItem.Name = "مساعدةToolStripMenuItem"
        مساعدةToolStripMenuItem.Size = New Size(77, 28)
        مساعدةToolStripMenuItem.Text = "مساعدة"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(781, 69)
        Button1.Name = "Button1"
        Button1.Size = New Size(140, 50)
        Button1.TabIndex = 18
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(502, 88)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(257, 31)
        DateTimePicker1.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(696, 60)
        Label1.Name = "Label1"
        Label1.Size = New Size(63, 25)
        Label1.TabIndex = 20
        Label1.Text = "Label1"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(781, 482)
        Button2.Name = "Button2"
        Button2.Size = New Size(140, 50)
        Button2.TabIndex = 21
        Button2.Text = "Button2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.Anchor = AnchorStyles.Top
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.ColumnHeadersHeight = 35
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6})
        DataGridView1.Location = New Point(32, 176)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RightToLeft = RightToLeft.Yes
        DataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 60
        DataGridView1.Size = New Size(885, 300)
        DataGridView1.TabIndex = 22
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "الرقم الوظيفي"
        Column1.MinimumWidth = 8
        Column1.Name = "Column1"
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "الاسم"
        Column2.MinimumWidth = 8
        Column2.Name = "Column2"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "الاساسي"
        Column3.MinimumWidth = 8
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "الاضافي"
        Column4.MinimumWidth = 8
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "الخصومات"
        Column5.MinimumWidth = 8
        Column5.Name = "Column5"
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "صافي الراتب"
        Column6.MinimumWidth = 8
        Column6.Name = "Column6"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(948, 544)
        Controls.Add(DataGridView1)
        Controls.Add(Button2)
        Controls.Add(Label1)
        Controls.Add(DateTimePicker1)
        Controls.Add(Button1)
        Controls.Add(MenuStrip1)
        Name = "Form4"
        Text = "Form4"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ملفToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents الموظفونToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents الرواتبالشهريةToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents الاستعلامToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents التقاريرToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents مساعدةToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
End Class
