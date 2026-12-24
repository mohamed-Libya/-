<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        ComboBox1 = New ComboBox()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Button2 = New Button()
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
        MenuStrip1.Size = New Size(1004, 29)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ملفToolStripMenuItem
        ' 
        ملفToolStripMenuItem.Name = "ملفToolStripMenuItem"
        ملفToolStripMenuItem.Size = New Size(56, 25)
        ملفToolStripMenuItem.Text = "ملف"
        ' 
        ' الموظفونToolStripMenuItem
        ' 
        الموظفونToolStripMenuItem.Name = "الموظفونToolStripMenuItem"
        الموظفونToolStripMenuItem.Size = New Size(92, 25)
        الموظفونToolStripMenuItem.Text = "الموظفون"
        ' 
        ' الرواتبالشهريةToolStripMenuItem
        ' 
        الرواتبالشهريةToolStripMenuItem.Name = "الرواتبالشهريةToolStripMenuItem"
        الرواتبالشهريةToolStripMenuItem.Size = New Size(128, 25)
        الرواتبالشهريةToolStripMenuItem.Text = "الرواتب الشهرية"
        ' 
        ' الاستعلامToolStripMenuItem
        ' 
        الاستعلامToolStripMenuItem.Name = "الاستعلامToolStripMenuItem"
        الاستعلامToolStripMenuItem.Size = New Size(84, 25)
        الاستعلامToolStripMenuItem.Text = "الاستعلام"
        ' 
        ' التقاريرToolStripMenuItem
        ' 
        التقاريرToolStripMenuItem.Name = "التقاريرToolStripMenuItem"
        التقاريرToolStripMenuItem.Size = New Size(72, 25)
        التقاريرToolStripMenuItem.Text = "التقارير"
        ' 
        ' مساعدةToolStripMenuItem
        ' 
        مساعدةToolStripMenuItem.Name = "مساعدةToolStripMenuItem"
        مساعدةToolStripMenuItem.Size = New Size(77, 25)
        مساعدةToolStripMenuItem.Text = "مساعدة"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(772, 74)
        Button1.Name = "Button1"
        Button1.Size = New Size(140, 50)
        Button1.TabIndex = 17
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(512, 91)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(240, 33)
        ComboBox1.TabIndex = 18
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(689, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(63, 25)
        Label1.TabIndex = 19
        Label1.Text = "Label1"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(75, 93)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(407, 31)
        TextBox1.TabIndex = 20
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(419, 65)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 25)
        Label2.TabIndex = 21
        Label2.Text = "Label2"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BorderStyle = BorderStyle.None
        DataGridView1.ColumnHeadersHeight = 35
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7})
        DataGridView1.Location = New Point(75, 165)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(837, 304)
        DataGridView1.TabIndex = 22
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "الشهر"
        Column1.MinimumWidth = 8
        Column1.Name = "Column1"
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "الرقم الوظيفي"
        Column2.MinimumWidth = 8
        Column2.Name = "Column2"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "الاسم"
        Column3.MinimumWidth = 8
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "الاساسي"
        Column4.MinimumWidth = 8
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "الاضافي"
        Column5.MinimumWidth = 8
        Column5.Name = "Column5"
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "الخصومات"
        Column6.MinimumWidth = 8
        Column6.Name = "Column6"
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "صافي الراتب"
        Column7.MinimumWidth = 8
        Column7.Name = "Column7"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(772, 482)
        Button2.Name = "Button2"
        Button2.Size = New Size(140, 50)
        Button2.TabIndex = 23
        Button2.Text = "Button2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1004, 620)
        Controls.Add(Button2)
        Controls.Add(DataGridView1)
        Controls.Add(Label2)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Controls.Add(ComboBox1)
        Controls.Add(Button1)
        Controls.Add(MenuStrip1)
        Name = "Form6"
        RightToLeft = RightToLeft.Yes
        Text = "Form3"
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
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button2 As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
End Class
