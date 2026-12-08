<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUtama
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
        Me.mnuUtama = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBukaStruk = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFolderStruk = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuKeluar = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTampilan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuWarnaLatar = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFontPesanan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBantuan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTentang = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.grpPelanggan = New System.Windows.Forms.GroupBox()
        Me.nudMeja = New System.Windows.Forms.NumericUpDown()
        Me.lblMeja = New System.Windows.Forms.Label()
        Me.txtPelanggan = New System.Windows.Forms.TextBox()
        Me.lblPelanggan = New System.Windows.Forms.Label()
        Me.grpMenu = New System.Windows.Forms.GroupBox()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.nudJumlah = New System.Windows.Forms.NumericUpDown()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.lblHarga = New System.Windows.Forms.Label()
        Me.lblJudulHarga = New System.Windows.Forms.Label()
        Me.cboMenu = New System.Windows.Forms.ComboBox()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.grpBayar = New System.Windows.Forms.GroupBox()
        Me.btnBaru = New System.Windows.Forms.Button()
        Me.btnBayar = New System.Windows.Forms.Button()
        Me.lblDiskon = New System.Windows.Forms.Label()
        Me.hsbDiskon = New System.Windows.Forms.HScrollBar()
        Me.lblJudulDiskon = New System.Windows.Forms.Label()
        Me.rbQris = New System.Windows.Forms.RadioButton()
        Me.rbTunai = New System.Windows.Forms.RadioButton()
        Me.lblMetode = New System.Windows.Forms.Label()
        Me.lvPesanan = New System.Windows.Forms.ListView()
        Me.colMenu = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colHarga = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colQty = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colSubtotal = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.pnlTotal = New System.Windows.Forms.Panel()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblJudulTotal = New System.Windows.Forms.Label()
        Me.lblPajak = New System.Windows.Forms.Label()
        Me.lblJudulPajak = New System.Windows.Forms.Label()
        Me.lblPotongan = New System.Windows.Forms.Label()
        Me.lblJudulPotongan = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblJudulSubtotal = New System.Windows.Forms.Label()
        Me.dlgBuka = New System.Windows.Forms.OpenFileDialog()
        Me.dlgFolder = New System.Windows.Forms.FolderBrowserDialog()
        Me.dlgWarna = New System.Windows.Forms.ColorDialog()
        Me.dlgFont = New System.Windows.Forms.FontDialog()
        Me.mnuUtama.SuspendLayout()
        Me.grpPelanggan.SuspendLayout()
        CType(Me.nudMeja, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpMenu.SuspendLayout()
        CType(Me.nudJumlah, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpBayar.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuUtama
        '
        Me.mnuUtama.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuTampilan, Me.mnuBantuan})
        Me.mnuUtama.Location = New System.Drawing.Point(0, 0)
        Me.mnuUtama.Name = "mnuUtama"
        Me.mnuUtama.Size = New System.Drawing.Size(800, 24)
        Me.mnuUtama.TabIndex = 0
        Me.mnuUtama.Text = "MenuStrip1"
        '
        'mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuBukaStruk, Me.mnuFolderStruk, Me.mnuSeparator1, Me.mnuKeluar})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(37, 20)
        Me.mnuFile.Text = "&File"
        '
        'mnuBukaStruk
        '
        Me.mnuBukaStruk.Name = "mnuBukaStruk"
        Me.mnuBukaStruk.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.mnuBukaStruk.Size = New System.Drawing.Size(230, 22)
        Me.mnuBukaStruk.Text = "&Buka Struk..."
        '
        'mnuFolderStruk
        '
        Me.mnuFolderStruk.Name = "mnuFolderStruk"
        Me.mnuFolderStruk.Size = New System.Drawing.Size(230, 22)
        Me.mnuFolderStruk.Text = "Atur &Folder Struk..."
        '
        'mnuSeparator1
        '
        Me.mnuSeparator1.Name = "mnuSeparator1"
        Me.mnuSeparator1.Size = New System.Drawing.Size(227, 6)
        '
        'mnuKeluar
        '
        Me.mnuKeluar.Name = "mnuKeluar"
        Me.mnuKeluar.Size = New System.Drawing.Size(230, 22)
        Me.mnuKeluar.Text = "&Keluar"
        '
        'mnuTampilan
        '
        Me.mnuTampilan.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuWarnaLatar, Me.mnuFontPesanan})
        Me.mnuTampilan.Name = "mnuTampilan"
        Me.mnuTampilan.Size = New System.Drawing.Size(66, 20)
        Me.mnuTampilan.Text = "&Tampilan"
        '
        'mnuWarnaLatar
        '
        Me.mnuWarnaLatar.Name = "mnuWarnaLatar"
        Me.mnuWarnaLatar.Size = New System.Drawing.Size(210, 22)
        Me.mnuWarnaLatar.Text = "&Warna Latar..."
        '
        'mnuFontPesanan
        '
        Me.mnuFontPesanan.Name = "mnuFontPesanan"
        Me.mnuFontPesanan.Size = New System.Drawing.Size(210, 22)
        Me.mnuFontPesanan.Text = "&Font Daftar Pesanan..."
        '
        'mnuBantuan
        '
        Me.mnuBantuan.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuTentang})
        Me.mnuBantuan.Name = "mnuBantuan"
        Me.mnuBantuan.Size = New System.Drawing.Size(62, 20)
        Me.mnuBantuan.Text = "&Bantuan"
        '
        'mnuTentang
        '
        Me.mnuTentang.Name = "mnuTentang"
        Me.mnuTentang.Size = New System.Drawing.Size(180, 22)
        Me.mnuTentang.Text = "&Tentang Aplikasi"
        '
        'pnlHeader
        '
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 24)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(800, 60)
        Me.pnlHeader.TabIndex = 1
        '
        'grpPelanggan
        '
        Me.grpPelanggan.Controls.Add(Me.nudMeja)
        Me.grpPelanggan.Controls.Add(Me.lblMeja)
        Me.grpPelanggan.Controls.Add(Me.txtPelanggan)
        Me.grpPelanggan.Controls.Add(Me.lblPelanggan)
        Me.grpPelanggan.Location = New System.Drawing.Point(12, 95)
        Me.grpPelanggan.Name = "grpPelanggan"
        Me.grpPelanggan.Size = New System.Drawing.Size(370, 90)
        Me.grpPelanggan.TabIndex = 2
        Me.grpPelanggan.TabStop = False
        Me.grpPelanggan.Text = "Data Pelanggan"
        '
        'nudMeja
        '
        Me.nudMeja.Location = New System.Drawing.Point(125, 55)
        Me.nudMeja.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudMeja.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudMeja.Name = "nudMeja"
        Me.nudMeja.Size = New System.Drawing.Size(70, 23)
        Me.nudMeja.TabIndex = 3
        Me.nudMeja.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblMeja
        '
        Me.lblMeja.AutoSize = True
        Me.lblMeja.Location = New System.Drawing.Point(15, 58)
        Me.lblMeja.Name = "lblMeja"
        Me.lblMeja.Size = New System.Drawing.Size(55, 15)
        Me.lblMeja.TabIndex = 2
        Me.lblMeja.Text = "No. Meja"
        '
        'txtPelanggan
        '
        Me.txtPelanggan.Location = New System.Drawing.Point(125, 24)
        Me.txtPelanggan.MaxLength = 30
        Me.txtPelanggan.Name = "txtPelanggan"
        Me.txtPelanggan.Size = New System.Drawing.Size(225, 23)
        Me.txtPelanggan.TabIndex = 1
        '
        'lblPelanggan
        '
        Me.lblPelanggan.AutoSize = True
        Me.lblPelanggan.Location = New System.Drawing.Point(15, 27)
        Me.lblPelanggan.Name = "lblPelanggan"
        Me.lblPelanggan.Size = New System.Drawing.Size(92, 15)
        Me.lblPelanggan.TabIndex = 0
        Me.lblPelanggan.Text = "Nama Pelanggan"
        '
        'grpMenu
        '
        Me.grpMenu.Controls.Add(Me.btnHapus)
        Me.grpMenu.Controls.Add(Me.btnTambah)
        Me.grpMenu.Controls.Add(Me.nudJumlah)
        Me.grpMenu.Controls.Add(Me.lblJumlah)
        Me.grpMenu.Controls.Add(Me.lblHarga)
        Me.grpMenu.Controls.Add(Me.lblJudulHarga)
        Me.grpMenu.Controls.Add(Me.cboMenu)
        Me.grpMenu.Controls.Add(Me.lblMenu)
        Me.grpMenu.Location = New System.Drawing.Point(12, 193)
        Me.grpMenu.Name = "grpMenu"
        Me.grpMenu.Size = New System.Drawing.Size(370, 162)
        Me.grpMenu.TabIndex = 3
        Me.grpMenu.TabStop = False
        Me.grpMenu.Text = "Pilih Menu"
        '
        'btnHapus
        '
        Me.btnHapus.Location = New System.Drawing.Point(250, 122)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(100, 30)
        Me.btnHapus.TabIndex = 7
        Me.btnHapus.Text = "Hapus Item"
        Me.btnHapus.UseVisualStyleBackColor = True
        '
        'btnTambah
        '
        Me.btnTambah.Location = New System.Drawing.Point(125, 122)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(120, 30)
        Me.btnTambah.TabIndex = 6
        Me.btnTambah.Text = "Tambah Pesanan"
        Me.btnTambah.UseVisualStyleBackColor = True
        '
        'nudJumlah
        '
        Me.nudJumlah.Location = New System.Drawing.Point(125, 90)
        Me.nudJumlah.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudJumlah.Name = "nudJumlah"
        Me.nudJumlah.Size = New System.Drawing.Size(70, 23)
        Me.nudJumlah.TabIndex = 5
        Me.nudJumlah.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblJumlah
        '
        Me.lblJumlah.AutoSize = True
        Me.lblJumlah.Location = New System.Drawing.Point(15, 93)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(45, 15)
        Me.lblJumlah.TabIndex = 4
        Me.lblJumlah.Text = "Jumlah"
        '
        'lblHarga
        '
        Me.lblHarga.AutoSize = True
        Me.lblHarga.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHarga.Location = New System.Drawing.Point(122, 62)
        Me.lblHarga.Name = "lblHarga"
        Me.lblHarga.Size = New System.Drawing.Size(31, 15)
        Me.lblHarga.TabIndex = 3
        Me.lblHarga.Text = "Rp 0"
        '
        'lblJudulHarga
        '
        Me.lblJudulHarga.AutoSize = True
        Me.lblJudulHarga.Location = New System.Drawing.Point(15, 62)
        Me.lblJudulHarga.Name = "lblJudulHarga"
        Me.lblJudulHarga.Size = New System.Drawing.Size(39, 15)
        Me.lblJudulHarga.TabIndex = 2
        Me.lblJudulHarga.Text = "Harga"
        '
        'cboMenu
        '
        Me.cboMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMenu.FormattingEnabled = True
        Me.cboMenu.Items.AddRange(New Object() {"Nasi Goreng", "Ayam Bakar", "Mie Ayam", "Soto Ayam", "Es Teh Manis", "Jus Jeruk"})
        Me.cboMenu.Location = New System.Drawing.Point(125, 27)
        Me.cboMenu.Name = "cboMenu"
        Me.cboMenu.Size = New System.Drawing.Size(225, 23)
        Me.cboMenu.TabIndex = 1
        '
        'lblMenu
        '
        Me.lblMenu.AutoSize = True
        Me.lblMenu.Location = New System.Drawing.Point(15, 30)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Size = New System.Drawing.Size(38, 15)
        Me.lblMenu.TabIndex = 0
        Me.lblMenu.Text = "Menu"
        '
        'grpBayar
        '
        Me.grpBayar.Controls.Add(Me.btnBaru)
        Me.grpBayar.Controls.Add(Me.btnBayar)
        Me.grpBayar.Controls.Add(Me.lblDiskon)
        Me.grpBayar.Controls.Add(Me.hsbDiskon)
        Me.grpBayar.Controls.Add(Me.lblJudulDiskon)
        Me.grpBayar.Controls.Add(Me.rbQris)
        Me.grpBayar.Controls.Add(Me.rbTunai)
        Me.grpBayar.Controls.Add(Me.lblMetode)
        Me.grpBayar.Location = New System.Drawing.Point(12, 363)
        Me.grpBayar.Name = "grpBayar"
        Me.grpBayar.Size = New System.Drawing.Size(370, 170)
        Me.grpBayar.TabIndex = 4
        Me.grpBayar.TabStop = False
        Me.grpBayar.Text = "Pembayaran"
        '
        'btnBaru
        '
        Me.btnBaru.Location = New System.Drawing.Point(190, 110)
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(160, 45)
        Me.btnBaru.TabIndex = 7
        Me.btnBaru.Text = "Transaksi Baru"
        Me.btnBaru.UseVisualStyleBackColor = True
        '
        'btnBayar
        '
        Me.btnBayar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBayar.Location = New System.Drawing.Point(15, 110)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(165, 45)
        Me.btnBayar.TabIndex = 6
        Me.btnBayar.Text = "BAYAR"
        Me.btnBayar.UseVisualStyleBackColor = True
        '
        'lblDiskon
        '
        Me.lblDiskon.AutoSize = True
        Me.lblDiskon.Location = New System.Drawing.Point(315, 66)
        Me.lblDiskon.Name = "lblDiskon"
        Me.lblDiskon.Size = New System.Drawing.Size(23, 15)
        Me.lblDiskon.TabIndex = 5
        Me.lblDiskon.Text = "0%"
        '
        'hsbDiskon
        '
        Me.hsbDiskon.LargeChange = 1
        Me.hsbDiskon.Location = New System.Drawing.Point(125, 64)
        Me.hsbDiskon.Maximum = 50
        Me.hsbDiskon.Name = "hsbDiskon"
        Me.hsbDiskon.Size = New System.Drawing.Size(180, 20)
        Me.hsbDiskon.TabIndex = 4
        '
        'lblJudulDiskon
        '
        Me.lblJudulDiskon.AutoSize = True
        Me.lblJudulDiskon.Location = New System.Drawing.Point(15, 66)
        Me.lblJudulDiskon.Name = "lblJudulDiskon"
        Me.lblJudulDiskon.Size = New System.Drawing.Size(42, 15)
        Me.lblJudulDiskon.TabIndex = 3
        Me.lblJudulDiskon.Text = "Diskon"
        '
        'rbQris
        '
        Me.rbQris.AutoSize = True
        Me.rbQris.Location = New System.Drawing.Point(200, 28)
        Me.rbQris.Name = "rbQris"
        Me.rbQris.Size = New System.Drawing.Size(48, 19)
        Me.rbQris.TabIndex = 2
        Me.rbQris.Text = "QRIS"
        Me.rbQris.UseVisualStyleBackColor = True
        '
        'rbTunai
        '
        Me.rbTunai.AutoSize = True
        Me.rbTunai.Checked = True
        Me.rbTunai.Location = New System.Drawing.Point(125, 28)
        Me.rbTunai.Name = "rbTunai"
        Me.rbTunai.Size = New System.Drawing.Size(53, 19)
        Me.rbTunai.TabIndex = 1
        Me.rbTunai.TabStop = True
        Me.rbTunai.Text = "Tunai"
        Me.rbTunai.UseVisualStyleBackColor = True
        '
        'lblMetode
        '
        Me.lblMetode.AutoSize = True
        Me.lblMetode.Location = New System.Drawing.Point(15, 30)
        Me.lblMetode.Name = "lblMetode"
        Me.lblMetode.Size = New System.Drawing.Size(78, 15)
        Me.lblMetode.TabIndex = 0
        Me.lblMetode.Text = "Metode Bayar"
        '
        'lvPesanan
        '
        Me.lvPesanan.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colMenu, Me.colHarga, Me.colQty, Me.colSubtotal})
        Me.lvPesanan.FullRowSelect = True
        Me.lvPesanan.GridLines = True
        Me.lvPesanan.HideSelection = False
        Me.lvPesanan.Location = New System.Drawing.Point(395, 101)
        Me.lvPesanan.MultiSelect = False
        Me.lvPesanan.Name = "lvPesanan"
        Me.lvPesanan.Size = New System.Drawing.Size(393, 315)
        Me.lvPesanan.TabIndex = 5
        Me.lvPesanan.UseCompatibleStateImageBehavior = False
        Me.lvPesanan.View = System.Windows.Forms.View.Details
        '
        'colMenu
        '
        Me.colMenu.Text = "Menu"
        Me.colMenu.Width = 130
        '
        'colHarga
        '
        Me.colHarga.Text = "Harga"
        Me.colHarga.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.colHarga.Width = 85
        '
        'colQty
        '
        Me.colQty.Text = "Qty"
        Me.colQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.colQty.Width = 45
        '
        'colSubtotal
        '
        Me.colSubtotal.Text = "Subtotal"
        Me.colSubtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.colSubtotal.Width = 105
        '
        'pnlTotal
        '
        Me.pnlTotal.BackColor = System.Drawing.Color.White
        Me.pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlTotal.Controls.Add(Me.lblTotal)
        Me.pnlTotal.Controls.Add(Me.lblJudulTotal)
        Me.pnlTotal.Controls.Add(Me.lblPajak)
        Me.pnlTotal.Controls.Add(Me.lblJudulPajak)
        Me.pnlTotal.Controls.Add(Me.lblPotongan)
        Me.pnlTotal.Controls.Add(Me.lblJudulPotongan)
        Me.pnlTotal.Controls.Add(Me.lblSubtotal)
        Me.pnlTotal.Controls.Add(Me.lblJudulSubtotal)
        Me.pnlTotal.Location = New System.Drawing.Point(395, 424)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Size = New System.Drawing.Size(393, 109)
        Me.pnlTotal.TabIndex = 6
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.DarkRed
        Me.lblTotal.Location = New System.Drawing.Point(150, 74)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(230, 26)
        Me.lblTotal.TabIndex = 7
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulTotal
        '
        Me.lblJudulTotal.AutoSize = True
        Me.lblJudulTotal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulTotal.Location = New System.Drawing.Point(12, 77)
        Me.lblJudulTotal.Name = "lblJudulTotal"
        Me.lblJudulTotal.Size = New System.Drawing.Size(54, 21)
        Me.lblJudulTotal.TabIndex = 6
        Me.lblJudulTotal.Text = "TOTAL"
        '
        'lblPajak
        '
        Me.lblPajak.Location = New System.Drawing.Point(190, 52)
        Me.lblPajak.Name = "lblPajak"
        Me.lblPajak.Size = New System.Drawing.Size(190, 18)
        Me.lblPajak.TabIndex = 5
        Me.lblPajak.Text = "Rp 0"
        Me.lblPajak.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulPajak
        '
        Me.lblJudulPajak.AutoSize = True
        Me.lblJudulPajak.Location = New System.Drawing.Point(12, 54)
        Me.lblJudulPajak.Name = "lblJudulPajak"
        Me.lblJudulPajak.Size = New System.Drawing.Size(69, 15)
        Me.lblJudulPajak.TabIndex = 4
        Me.lblJudulPajak.Text = "Pajak (10%)"
        '
        'lblPotongan
        '
        Me.lblPotongan.Location = New System.Drawing.Point(190, 30)
        Me.lblPotongan.Name = "lblPotongan"
        Me.lblPotongan.Size = New System.Drawing.Size(190, 18)
        Me.lblPotongan.TabIndex = 3
        Me.lblPotongan.Text = "- Rp 0"
        Me.lblPotongan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulPotongan
        '
        Me.lblJudulPotongan.AutoSize = True
        Me.lblJudulPotongan.Location = New System.Drawing.Point(12, 32)
        Me.lblJudulPotongan.Name = "lblJudulPotongan"
        Me.lblJudulPotongan.Size = New System.Drawing.Size(42, 15)
        Me.lblJudulPotongan.TabIndex = 2
        Me.lblJudulPotongan.Text = "Diskon"
        '
        'lblSubtotal
        '
        Me.lblSubtotal.Location = New System.Drawing.Point(190, 8)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(190, 18)
        Me.lblSubtotal.TabIndex = 1
        Me.lblSubtotal.Text = "Rp 0"
        Me.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJudulSubtotal
        '
        Me.lblJudulSubtotal.AutoSize = True
        Me.lblJudulSubtotal.Location = New System.Drawing.Point(12, 10)
        Me.lblJudulSubtotal.Name = "lblJudulSubtotal"
        Me.lblJudulSubtotal.Size = New System.Drawing.Size(51, 15)
        Me.lblJudulSubtotal.TabIndex = 0
        Me.lblJudulSubtotal.Text = "Subtotal"
        '
        'dlgBuka
        '
        Me.dlgBuka.Filter = "File Teks (*.txt)|*.txt|Semua File (*.*)|*.*"
        Me.dlgBuka.Title = "Buka Struk"
        '
        'dlgFolder
        '
        Me.dlgFolder.Description = "Pilih folder untuk menyimpan struk"
        '
        'FormUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 545)
        Me.Controls.Add(Me.pnlTotal)
        Me.Controls.Add(Me.lvPesanan)
        Me.Controls.Add(Me.grpBayar)
        Me.Controls.Add(Me.grpMenu)
        Me.Controls.Add(Me.grpPelanggan)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.mnuUtama)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.mnuUtama
        Me.MaximizeBox = False
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kasir Restoran - Rumah Makan Nusantara"
        Me.mnuUtama.ResumeLayout(False)
        Me.mnuUtama.PerformLayout()
        Me.grpPelanggan.ResumeLayout(False)
        Me.grpPelanggan.PerformLayout()
        CType(Me.nudMeja, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpMenu.ResumeLayout(False)
        Me.grpMenu.PerformLayout()
        CType(Me.nudJumlah, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpBayar.ResumeLayout(False)
        Me.grpBayar.PerformLayout()
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlTotal.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mnuUtama As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBukaStruk As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFolderStruk As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuKeluar As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTampilan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuWarnaLatar As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFontPesanan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBantuan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTentang As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents grpPelanggan As System.Windows.Forms.GroupBox
    Friend WithEvents nudMeja As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblMeja As System.Windows.Forms.Label
    Friend WithEvents txtPelanggan As System.Windows.Forms.TextBox
    Friend WithEvents lblPelanggan As System.Windows.Forms.Label
    Friend WithEvents grpMenu As System.Windows.Forms.GroupBox
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents nudJumlah As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents lblHarga As System.Windows.Forms.Label
    Friend WithEvents lblJudulHarga As System.Windows.Forms.Label
    Friend WithEvents cboMenu As System.Windows.Forms.ComboBox
    Friend WithEvents lblMenu As System.Windows.Forms.Label
    Friend WithEvents grpBayar As System.Windows.Forms.GroupBox
    Friend WithEvents btnBaru As System.Windows.Forms.Button
    Friend WithEvents btnBayar As System.Windows.Forms.Button
    Friend WithEvents lblDiskon As System.Windows.Forms.Label
    Friend WithEvents hsbDiskon As System.Windows.Forms.HScrollBar
    Friend WithEvents lblJudulDiskon As System.Windows.Forms.Label
    Friend WithEvents rbQris As System.Windows.Forms.RadioButton
    Friend WithEvents rbTunai As System.Windows.Forms.RadioButton
    Friend WithEvents lblMetode As System.Windows.Forms.Label
    Friend WithEvents lvPesanan As System.Windows.Forms.ListView
    Friend WithEvents colMenu As System.Windows.Forms.ColumnHeader
    Friend WithEvents colHarga As System.Windows.Forms.ColumnHeader
    Friend WithEvents colQty As System.Windows.Forms.ColumnHeader
    Friend WithEvents colSubtotal As System.Windows.Forms.ColumnHeader
    Friend WithEvents pnlTotal As System.Windows.Forms.Panel
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents lblJudulTotal As System.Windows.Forms.Label
    Friend WithEvents lblPajak As System.Windows.Forms.Label
    Friend WithEvents lblJudulPajak As System.Windows.Forms.Label
    Friend WithEvents lblPotongan As System.Windows.Forms.Label
    Friend WithEvents lblJudulPotongan As System.Windows.Forms.Label
    Friend WithEvents lblSubtotal As System.Windows.Forms.Label
    Friend WithEvents lblJudulSubtotal As System.Windows.Forms.Label
    Friend WithEvents dlgBuka As System.Windows.Forms.OpenFileDialog
    Friend WithEvents dlgFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents dlgWarna As System.Windows.Forms.ColorDialog
    Friend WithEvents dlgFont As System.Windows.Forms.FontDialog
End Class
