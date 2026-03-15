<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        PictureBox1 = New PictureBox()
        ComboBox1 = New ComboBox()
        TextBox1 = New TextBox()
        txtDays = New TextBox()
        lblTotal = New TextBox()
        chGeneral = New CheckBox()
        chSemi = New CheckBox()
        chPrivate = New CheckBox()
        chLabTest = New CheckBox()
        chxray = New CheckBox()
        chSurgery = New CheckBox()
        Label8 = New Label()
        Label9 = New Label()
        lblSubtotal = New TextBox()
        lblVAT = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.ControlLightLight
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(285, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(285, 45)
        Label1.TabIndex = 0
        Label1.Text = "CALCULATE BILLS"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(191, 80)
        Label2.Name = "Label2"
        Label2.Size = New Size(38, 20)
        Label2.TabIndex = 1
        Label2.Text = "Title"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(156, 140)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 20)
        Label3.TabIndex = 2
        Label3.Text = "Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(140, 209)
        Label4.Name = "Label4"
        Label4.Size = New Size(81, 20)
        Label4.TabIndex = 3
        Label4.Text = "Ward Type"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(56, 302)
        Label5.Name = "Label5"
        Label5.Size = New Size(165, 20)
        Label5.TabIndex = 4
        Label5.Text = "Num.of Days Admitted"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(93, 378)
        Label6.Name = "Label6"
        Label6.Size = New Size(128, 20)
        Label6.TabIndex = 5
        Label6.Text = "Optional Services"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Wide Latin", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(56, 524)
        Label7.Name = "Label7"
        Label7.Size = New Size(171, 16)
        Label7.TabIndex = 6
        Label7.Text = "TOTAL (GHS)"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.SpringGreen
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Location = New Point(356, 516)
        Button1.Name = "Button1"
        Button1.Size = New Size(83, 33)
        Button1.TabIndex = 7
        Button1.Text = "Calculate"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ActiveCaptionText
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.ControlLight
        Button2.Location = New Point(776, 476)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 28)
        Button2.TabIndex = 8
        Button2.Text = "BACK"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.None
        PictureBox1.Image = My.Resources.Resources.bills
        PictureBox1.Location = New Point(671, 77)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(290, 233)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"MR", "MRS ", "MISS"})
        ComboBox1.Location = New Point(239, 77)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(210, 23)
        ComboBox1.TabIndex = 10
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(239, 137)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(210, 23)
        TextBox1.TabIndex = 11
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(239, 303)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(210, 23)
        txtDays.TabIndex = 13
        ' 
        ' lblTotal
        ' 
        lblTotal.Location = New Point(241, 522)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(100, 23)
        lblTotal.TabIndex = 15
        ' 
        ' chGeneral
        ' 
        chGeneral.AutoSize = True
        chGeneral.BackColor = Color.Transparent
        chGeneral.Location = New Point(256, 209)
        chGeneral.Name = "chGeneral"
        chGeneral.Size = New Size(168, 19)
        chGeneral.TabIndex = 16
        chGeneral.Text = "General Ward (200 per day)"
        chGeneral.UseVisualStyleBackColor = False
        ' 
        ' chSemi
        ' 
        chSemi.AutoSize = True
        chSemi.BackColor = Color.Transparent
        chSemi.Location = New Point(256, 234)
        chSemi.Name = "chSemi"
        chSemi.Size = New Size(164, 19)
        chSemi.TabIndex = 17
        chSemi.Text = "Semi-Private (350 per day)"
        chSemi.UseVisualStyleBackColor = False
        ' 
        ' chPrivate
        ' 
        chPrivate.AutoSize = True
        chPrivate.BackColor = Color.Transparent
        chPrivate.Location = New Point(256, 259)
        chPrivate.Name = "chPrivate"
        chPrivate.Size = New Size(164, 19)
        chPrivate.TabIndex = 18
        chPrivate.Text = "Private Ward (500 per day)"
        chPrivate.UseVisualStyleBackColor = False
        ' 
        ' chLabTest
        ' 
        chLabTest.AutoSize = True
        chLabTest.BackColor = Color.Transparent
        chLabTest.Location = New Point(256, 354)
        chLabTest.Name = "chLabTest"
        chLabTest.Size = New Size(97, 19)
        chLabTest.TabIndex = 19
        chLabTest.Text = "Lab Test (150)"
        chLabTest.UseVisualStyleBackColor = False
        ' 
        ' chxray
        ' 
        chxray.AutoSize = True
        chxray.BackColor = Color.Transparent
        chxray.Location = New Point(256, 378)
        chxray.Name = "chxray"
        chxray.Size = New Size(85, 19)
        chxray.TabIndex = 20
        chxray.Text = "X-rAY (100)"
        chxray.UseVisualStyleBackColor = False
        ' 
        ' chSurgery
        ' 
        chSurgery.AutoSize = True
        chSurgery.BackColor = Color.Transparent
        chSurgery.Location = New Point(256, 403)
        chSurgery.Name = "chSurgery"
        chSurgery.Size = New Size(101, 19)
        chSurgery.TabIndex = 21
        chSurgery.Text = "Surgery (1000)"
        chSurgery.UseVisualStyleBackColor = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Location = New Point(152, 437)
        Label8.Name = "Label8"
        Label8.Size = New Size(88, 15)
        Label8.TabIndex = 22
        Label8.Text = "Subtotal (GHS:)"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Location = New Point(147, 484)
        Label9.Name = "Label9"
        Label9.Size = New Size(88, 15)
        Label9.TabIndex = 23
        Label9.Text = "VAT 12% (GHS:)"
        ' 
        ' lblSubtotal
        ' 
        lblSubtotal.Location = New Point(241, 434)
        lblSubtotal.Name = "lblSubtotal"
        lblSubtotal.Size = New Size(100, 23)
        lblSubtotal.TabIndex = 24
        ' 
        ' lblVAT
        ' 
        lblVAT.Location = New Point(241, 481)
        lblVAT.Name = "lblVAT"
        lblVAT.Size = New Size(100, 23)
        lblVAT.TabIndex = 25
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(973, 549)
        Controls.Add(lblVAT)
        Controls.Add(lblSubtotal)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(chSurgery)
        Controls.Add(chxray)
        Controls.Add(chLabTest)
        Controls.Add(chPrivate)
        Controls.Add(chSemi)
        Controls.Add(chGeneral)
        Controls.Add(lblTotal)
        Controls.Add(txtDays)
        Controls.Add(TextBox1)
        Controls.Add(ComboBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form3"
        Text = "Form3"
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
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents lblTotal As TextBox
    Friend WithEvents chGeneral As CheckBox
    Friend WithEvents chSemi As CheckBox
    Friend WithEvents chPrivate As CheckBox
    Friend WithEvents chLabTest As CheckBox
    Friend WithEvents chxray As CheckBox
    Friend WithEvents chSurgery As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblSubtotal As TextBox
    Friend WithEvents lblVAT As TextBox
End Class
