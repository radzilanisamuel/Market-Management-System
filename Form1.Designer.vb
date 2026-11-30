<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSpecials
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSpecials))
        lblTitle = New Label()
        picShop = New PictureBox()
        lblSpecial = New Label()
        btnAmagwinya = New Button()
        btnAirtime = New Button()
        btnClear = New Button()
        btnExit = New Button()
        CType(picShop, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.CornflowerBlue
        lblTitle.Font = New Font("Microsoft Sans Serif", 14F)
        lblTitle.Location = New Point(12, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(279, 29)
        lblTitle.TabIndex = 0
        lblTitle.Text = "MaDlamini's Spaza Shop"
        ' 
        ' picShop
        ' 
        picShop.Image = CType(resources.GetObject("picShop.Image"), Image)
        picShop.Location = New Point(2, 61)
        picShop.Name = "picShop"
        picShop.Size = New Size(340, 229)
        picShop.SizeMode = PictureBoxSizeMode.Zoom
        picShop.TabIndex = 1
        picShop.TabStop = False
        ' 
        ' lblSpecial
        ' 
        lblSpecial.AutoSize = True
        lblSpecial.BorderStyle = BorderStyle.FixedSingle
        lblSpecial.Font = New Font("Microsoft Sans Serif", 11F)
        lblSpecial.Location = New Point(456, 61)
        lblSpecial.MaximumSize = New Size(250, 300)
        lblSpecial.MinimumSize = New Size(350, 220)
        lblSpecial.Name = "lblSpecial"
        lblSpecial.Size = New Size(350, 220)
        lblSpecial.TabIndex = 2
        lblSpecial.Text = "Today's special appears here [Label, empty at first]"
        lblSpecial.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnAmagwinya
        ' 
        btnAmagwinya.Location = New Point(26, 332)
        btnAmagwinya.Name = "btnAmagwinya"
        btnAmagwinya.Size = New Size(149, 29)
        btnAmagwinya.TabIndex = 3
        btnAmagwinya.Text = "Amagwinya"
        btnAmagwinya.UseVisualStyleBackColor = True
        ' 
        ' btnAirtime
        ' 
        btnAirtime.Location = New Point(210, 332)
        btnAirtime.Name = "btnAirtime"
        btnAirtime.Size = New Size(117, 29)
        btnAirtime.TabIndex = 4
        btnAirtime.Text = "Airtime"
        btnAirtime.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(360, 332)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(109, 29)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(495, 332)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(120, 29)
        btnExit.TabIndex = 6
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmSpecials
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1015, 596)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnAirtime)
        Controls.Add(btnAmagwinya)
        Controls.Add(lblSpecial)
        Controls.Add(picShop)
        Controls.Add(lblTitle)
        Name = "frmSpecials"
        Text = "MaDlamini's Spaza Shop"
        CType(picShop, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents picShop As PictureBox
    Friend WithEvents btnAmagwinya As Button
    Friend WithEvents btnAirtime As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Protected WithEvents lblSpecial As Label

End Class
