<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBayar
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
        Me.lblJudulTotal = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblJudulUang = New System.Windows.Forms.Label()
        Me.txtUang = New System.Windows.Forms.TextBox()
        Me.btnUangPas = New System.Windows.Forms.Button()
        Me.lblJudulKembalian = New System.Windows.Forms.Label()
        Me.lblKembalian = New System.Windows.Forms.Label()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblJudulTotal
        '
        Me.lblJudulTotal.AutoSize = True
        Me.lblJudulTotal.Location = New System.Drawing.Point(20, 22)
        Me.lblJudulTotal.Name = "lblJudulTotal"
        Me.lblJudulTotal.Size = New System.Drawing.Size(65, 15)
        Me.lblJudulTotal.TabIndex = 0
        Me.lblJudulTotal.Text = "Total Bayar"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.DarkRed
        Me.lblTotal.Location = New System.Drawing.Point(126, 18)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(43, 21)
        Me.lblTotal.TabIndex = 1
        Me.lblTotal.Text = "Rp 0"
        '
        'lblJudulUang
        '
        Me.lblJudulUang.AutoSize = True
        Me.lblJudulUang.Location = New System.Drawing.Point(20, 62)
        Me.lblJudulUang.Name = "lblJudulUang"
        Me.lblJudulUang.Size = New System.Drawing.Size(83, 15)
        Me.lblJudulUang.TabIndex = 2
        Me.lblJudulUang.Text = "Uang Diterima"
        '
        'txtUang
        '
        Me.txtUang.Location = New System.Drawing.Point(130, 59)
        Me.txtUang.MaxLength = 12
        Me.txtUang.Name = "txtUang"
        Me.txtUang.Size = New System.Drawing.Size(175, 23)
        Me.txtUang.TabIndex = 3
        Me.txtUang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnUangPas
        '
        Me.btnUangPas.Location = New System.Drawing.Point(130, 88)
        Me.btnUangPas.Name = "btnUangPas"
        Me.btnUangPas.Size = New System.Drawing.Size(80, 26)
        Me.btnUangPas.TabIndex = 4
        Me.btnUangPas.Text = "Uang Pas"
        Me.btnUangPas.UseVisualStyleBackColor = True
        '
        'lblJudulKembalian
        '
        Me.lblJudulKembalian.AutoSize = True
        Me.lblJudulKembalian.Location = New System.Drawing.Point(20, 128)
        Me.lblJudulKembalian.Name = "lblJudulKembalian"
        Me.lblJudulKembalian.Size = New System.Drawing.Size(62, 15)
        Me.lblJudulKembalian.TabIndex = 5
        Me.lblJudulKembalian.Text = "Kembalian"
        '
        'lblKembalian
        '
        Me.lblKembalian.AutoSize = True
        Me.lblKembalian.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKembalian.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblKembalian.Location = New System.Drawing.Point(126, 125)
        Me.lblKembalian.Name = "lblKembalian"
        Me.lblKembalian.Size = New System.Drawing.Size(39, 20)
        Me.lblKembalian.TabIndex = 6
        Me.lblKembalian.Text = "Rp 0"
        '
        'btnOK
        '
        Me.btnOK.Location = New System.Drawing.Point(130, 162)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(85, 32)
        Me.btnOK.TabIndex = 7
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'btnBatal
        '
        Me.btnBatal.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnBatal.Location = New System.Drawing.Point(220, 162)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(85, 32)
        Me.btnBatal.TabIndex = 8
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        'FormBayar
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnBatal
        Me.ClientSize = New System.Drawing.Size(330, 210)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.lblKembalian)
        Me.Controls.Add(Me.lblJudulKembalian)
        Me.Controls.Add(Me.btnUangPas)
        Me.Controls.Add(Me.txtUang)
        Me.Controls.Add(Me.lblJudulUang)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblJudulTotal)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormBayar"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Pembayaran Tunai"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudulTotal As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents lblJudulUang As System.Windows.Forms.Label
    Friend WithEvents txtUang As System.Windows.Forms.TextBox
    Friend WithEvents btnUangPas As System.Windows.Forms.Button
    Friend WithEvents lblJudulKembalian As System.Windows.Forms.Label
    Friend WithEvents lblKembalian As System.Windows.Forms.Label
    Friend WithEvents btnOK As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
End Class
