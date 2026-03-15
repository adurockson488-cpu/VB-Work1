<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        TextBox1 = New TextBox()
        txtGPA = New TextBox()
        txtFamily = New TextBox()
        txtAmount = New TextBox()
        txtMonthly = New TextBox()
        txtTotalRepayment = New TextBox()
        btnEligible = New Button()
        btnRepay = New Button()
        Button3 = New Button()
        Button4 = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(364, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(261, 45)
        Label1.TabIndex = 0
        Label1.Text = "STUDENT LOAN"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(221, 116)
        Label2.Name = "Label2"
        Label2.Size = New Size(54, 20)
        Label2.TabIndex = 1
        Label2.Text = "Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(231, 178)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 20)
        Label3.TabIndex = 2
        Label3.Text = "GPA:" & vbCrLf
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(60, 239)
        Label4.Name = "Label4"
        Label4.Size = New Size(207, 20)
        Label4.TabIndex = 3
        Label4.Text = "Family Annual Income (GHS:)"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(116, 297)
        Label5.Name = "Label5"
        Label5.Size = New Size(148, 20)
        Label5.TabIndex = 4
        Label5.Text = "Loan Amount (GHS):"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(72, 353)
        Label6.Name = "Label6"
        Label6.Size = New Size(195, 20)
        Label6.TabIndex = 5
        Label6.Text = "Monthly Repayment (GHS:)"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(102, 425)
        Label7.Name = "Label7"
        Label7.Size = New Size(170, 20)
        Label7.TabIndex = 6
        Label7.Text = "Total Repayment (GHS:)"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(289, 116)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(210, 23)
        TextBox1.TabIndex = 7
        ' 
        ' txtGPA
        ' 
        txtGPA.Location = New Point(289, 175)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(210, 23)
        txtGPA.TabIndex = 8
        ' 
        ' txtFamily
        ' 
        txtFamily.Location = New Point(289, 236)
        txtFamily.Name = "txtFamily"
        txtFamily.Size = New Size(210, 23)
        txtFamily.TabIndex = 9
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(289, 294)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(210, 23)
        txtAmount.TabIndex = 10
        ' 
        ' txtMonthly
        ' 
        txtMonthly.Location = New Point(311, 350)
        txtMonthly.Name = "txtMonthly"
        txtMonthly.Size = New Size(149, 23)
        txtMonthly.TabIndex = 11
        ' 
        ' txtTotalRepayment
        ' 
        txtTotalRepayment.Location = New Point(311, 421)
        txtTotalRepayment.Name = "txtTotalRepayment"
        txtTotalRepayment.Size = New Size(149, 23)
        txtTotalRepayment.TabIndex = 12
        ' 
        ' btnEligible
        ' 
        btnEligible.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnEligible.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        btnEligible.FlatStyle = FlatStyle.Flat
        btnEligible.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEligible.Location = New Point(496, 421)
        btnEligible.Name = "btnEligible"
        btnEligible.Size = New Size(129, 37)
        btnEligible.TabIndex = 13
        btnEligible.Text = "Check Eligibility"
        btnEligible.UseVisualStyleBackColor = False
        ' 
        ' btnRepay
        ' 
        btnRepay.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRepay.Location = New Point(650, 421)
        btnRepay.Name = "btnRepay"
        btnRepay.Size = New Size(106, 37)
        btnRepay.TabIndex = 14
        btnRepay.Text = "Repayment"
        btnRepay.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Black
        Button3.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.Control
        Button3.Location = New Point(762, 489)
        Button3.Name = "Button3"
        Button3.Size = New Size(81, 31)
        Button3.TabIndex = 15
        Button3.Text = "BACK"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.Red
        Button4.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(882, 489)
        Button4.Name = "Button4"
        Button4.Size = New Size(75, 31)
        Button4.TabIndex = 16
        Button4.Text = "Close"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.studentloan
        PictureBox1.Location = New Point(578, 89)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(301, 255)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.loan
        ClientSize = New Size(969, 541)
        Controls.Add(PictureBox1)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(btnRepay)
        Controls.Add(btnEligible)
        Controls.Add(txtTotalRepayment)
        Controls.Add(txtMonthly)
        Controls.Add(txtAmount)
        Controls.Add(txtFamily)
        Controls.Add(txtGPA)
        Controls.Add(TextBox1)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form4"
        Text = "Form4"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents txtFamily As TextBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents txtMonthly As TextBox
    Friend WithEvents txtTotalRepayment As TextBox
    Friend WithEvents btnEligible As Button
    Friend WithEvents btnRepay As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
