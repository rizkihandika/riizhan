<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormStruk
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
        Me.rtbStruk = New System.Windows.Forms.RichTextBox()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnTutup = New System.Windows.Forms.Button()
        Me.dlgSimpan = New System.Windows.Forms.SaveFileDialog()
        Me.SuspendLayout()
        '
        'rtbStruk
        '
        Me.rtbStruk.BackColor = System.Drawing.Color.White
        Me.rtbStruk.Font = New System.Drawing.Font("Consolas", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtbStruk.Location = New System.Drawing.Point(12, 12)
        Me.rtbStruk.Name = "rtbStruk"
        Me.rtbStruk.ReadOnly = True
        Me.rtbStruk.Size = New System.Drawing.Size(356, 400)
        Me.rtbStruk.TabIndex = 0
        Me.rtbStruk.Text = ""
        Me.rtbStruk.WordWrap = False
        '
        'btnSimpan
        '
        Me.btnSimpan.Location = New System.Drawing.Point(168, 424)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(95, 32)
        Me.btnSimpan.TabIndex = 1
        Me.btnSimpan.Text = "Simpan..."
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'btnTutup
        '
        Me.btnTutup.Location = New System.Drawing.Point(273, 424)
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Size = New System.Drawing.Size(95, 32)
        Me.btnTutup.TabIndex = 2
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.UseVisualStyleBackColor = True
        '
        'dlgSimpan
        '
        Me.dlgSimpan.DefaultExt = "txt"
        Me.dlgSimpan.Filter = "File Teks (*.txt)|*.txt"
        Me.dlgSimpan.Title = "Simpan Struk"
        '
        'FormStruk
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnTutup
        Me.ClientSize = New System.Drawing.Size(380, 468)
        Me.Controls.Add(Me.btnTutup)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.rtbStruk)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormStruk"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Struk Pembayaran"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents rtbStruk As System.Windows.Forms.RichTextBox
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnTutup As System.Windows.Forms.Button
    Friend WithEvents dlgSimpan As System.Windows.Forms.SaveFileDialog
End Class
