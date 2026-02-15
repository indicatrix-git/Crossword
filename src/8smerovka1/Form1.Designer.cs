namespace _8smerovka
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.listBoxNevyriesene = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.suborToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.načítajToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uložToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.koniecToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.riešiteľToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vyriešVšetkoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aktuálneSlovoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zrušRiešeniaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nováToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nováSieťToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.editáciaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lúštenieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exampleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listBoxVyriesene = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusFileName = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripMod = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripRiesenie = new System.Windows.Forms.ToolStripStatusLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.hScrollBar1 = new System.Windows.Forms.HScrollBar();
            this.vScrollBar1 = new System.Windows.Forms.VScrollBar();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBoxAdd = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.labelN1 = new System.Windows.Forms.Label();
            this.textBoxPocx = new System.Windows.Forms.TextBox();
            this.textBoxPocy = new System.Windows.Forms.TextBox();
            this.labelN2 = new System.Windows.Forms.Label();
            this.labelN3 = new System.Windows.Forms.Label();
            this.labelN4 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(12, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(622, 496);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDoubleClick);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // listBoxNevyriesene
            // 
            this.listBoxNevyriesene.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listBoxNevyriesene.FormattingEnabled = true;
            this.listBoxNevyriesene.Location = new System.Drawing.Point(661, 52);
            this.listBoxNevyriesene.Name = "listBoxNevyriesene";
            this.listBoxNevyriesene.Size = new System.Drawing.Size(119, 316);
            this.listBoxNevyriesene.TabIndex = 1;
            this.listBoxNevyriesene.DoubleClick += new System.EventHandler(this.listBox1_DoubleClick);
            this.listBoxNevyriesene.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.listBoxNevyriesene_KeyPress);
            this.listBoxNevyriesene.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBoxNevyriesene_KeyDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.suborToolStripMenuItem,
            this.riešiteľToolStripMenuItem,
            this.nováToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(792, 24);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // suborToolStripMenuItem
            // 
            this.suborToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.načítajToolStripMenuItem,
            this.uložToolStripMenuItem,
            this.toolStripSeparator2,
            this.koniecToolStripMenuItem});
            this.suborToolStripMenuItem.Name = "suborToolStripMenuItem";
            this.suborToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.suborToolStripMenuItem.Text = "Subor";
            // 
            // načítajToolStripMenuItem
            // 
            this.načítajToolStripMenuItem.Name = "načítajToolStripMenuItem";
            this.načítajToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.načítajToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.načítajToolStripMenuItem.Text = "Načítaj...";
            this.načítajToolStripMenuItem.Click += new System.EventHandler(this.načítajToolStripMenuItem_Click);
            // 
            // uložToolStripMenuItem
            // 
            this.uložToolStripMenuItem.Name = "uložToolStripMenuItem";
            this.uložToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.uložToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.uložToolStripMenuItem.Text = "Ulož...";
            this.uložToolStripMenuItem.Click += new System.EventHandler(this.uložToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(149, 6);
            // 
            // koniecToolStripMenuItem
            // 
            this.koniecToolStripMenuItem.Name = "koniecToolStripMenuItem";
            this.koniecToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.X)));
            this.koniecToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.koniecToolStripMenuItem.Text = "Koniec";
            this.koniecToolStripMenuItem.Click += new System.EventHandler(this.koniecToolStripMenuItem_Click);
            // 
            // riešiteľToolStripMenuItem
            // 
            this.riešiteľToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.vyriešVšetkoToolStripMenuItem,
            this.aktuálneSlovoToolStripMenuItem,
            this.zrušRiešeniaToolStripMenuItem});
            this.riešiteľToolStripMenuItem.Name = "riešiteľToolStripMenuItem";
            this.riešiteľToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.riešiteľToolStripMenuItem.Text = "Riešiteľ";
            // 
            // vyriešVšetkoToolStripMenuItem
            // 
            this.vyriešVšetkoToolStripMenuItem.Name = "vyriešVšetkoToolStripMenuItem";
            this.vyriešVšetkoToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.vyriešVšetkoToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.vyriešVšetkoToolStripMenuItem.Text = "Vyrieš všetko";
            this.vyriešVšetkoToolStripMenuItem.Click += new System.EventHandler(this.vyriešVšetkoToolStripMenuItem_Click);
            // 
            // aktuálneSlovoToolStripMenuItem
            // 
            this.aktuálneSlovoToolStripMenuItem.Name = "aktuálneSlovoToolStripMenuItem";
            this.aktuálneSlovoToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F7;
            this.aktuálneSlovoToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.aktuálneSlovoToolStripMenuItem.Text = "Aktuálne slovo";
            this.aktuálneSlovoToolStripMenuItem.Click += new System.EventHandler(this.aktuálneSlovoToolStripMenuItem_Click);
            // 
            // zrušRiešeniaToolStripMenuItem
            // 
            this.zrušRiešeniaToolStripMenuItem.Name = "zrušRiešeniaToolStripMenuItem";
            this.zrušRiešeniaToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
            this.zrušRiešeniaToolStripMenuItem.Size = new System.Drawing.Size(193, 22);
            this.zrušRiešeniaToolStripMenuItem.Text = "Zruš riešenia";
            this.zrušRiešeniaToolStripMenuItem.Click += new System.EventHandler(this.zrušRiešeniaToolStripMenuItem_Click);
            // 
            // nováToolStripMenuItem
            // 
            this.nováToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nováSieťToolStripMenuItem,
            this.toolStripSeparator1,
            this.editáciaToolStripMenuItem,
            this.lúštenieToolStripMenuItem});
            this.nováToolStripMenuItem.Name = "nováToolStripMenuItem";
            this.nováToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.nováToolStripMenuItem.Text = "Režim";
            // 
            // nováSieťToolStripMenuItem
            // 
            this.nováSieťToolStripMenuItem.Name = "nováSieťToolStripMenuItem";
            this.nováSieťToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.nováSieťToolStripMenuItem.Text = "Nová sieť...";
            this.nováSieťToolStripMenuItem.Click += new System.EventHandler(this.nováSieťToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(149, 6);
            // 
            // editáciaToolStripMenuItem
            // 
            this.editáciaToolStripMenuItem.Checked = true;
            this.editáciaToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.editáciaToolStripMenuItem.Name = "editáciaToolStripMenuItem";
            this.editáciaToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.editáciaToolStripMenuItem.Text = "Editovací mód";
            this.editáciaToolStripMenuItem.Click += new System.EventHandler(this.editáciaToolStripMenuItem_Click);
            // 
            // lúštenieToolStripMenuItem
            // 
            this.lúštenieToolStripMenuItem.Name = "lúštenieToolStripMenuItem";
            this.lúštenieToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.lúštenieToolStripMenuItem.Text = "Hrací mód";
            this.lúštenieToolStripMenuItem.Click += new System.EventHandler(this.lúštenieToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem,
            this.exampleToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.aboutToolStripMenuItem.Text = "O aplikácií Crossword...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // exampleToolStripMenuItem
            // 
            this.exampleToolStripMenuItem.Name = "exampleToolStripMenuItem";
            this.exampleToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.E)));
            this.exampleToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.exampleToolStripMenuItem.Text = "Vzorový príklad";
            this.exampleToolStripMenuItem.Click += new System.EventHandler(this.exampleToolStripMenuItem_Click);
            // 
            // listBoxVyriesene
            // 
            this.listBoxVyriesene.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.listBoxVyriesene.FormattingEnabled = true;
            this.listBoxVyriesene.Location = new System.Drawing.Point(661, 421);
            this.listBoxVyriesene.Name = "listBoxVyriesene";
            this.listBoxVyriesene.Size = new System.Drawing.Size(119, 121);
            this.listBoxVyriesene.TabIndex = 5;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.toolStripStatusFileName,
            this.toolStripStatusLabel4,
            this.toolStripMod,
            this.toolStripStatusLabel3,
            this.toolStripRiesenie});
            this.statusStrip1.Location = new System.Drawing.Point(0, 551);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(792, 22);
            this.statusStrip1.TabIndex = 15;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel1.Text = "Súbor:";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(0, 17);
            // 
            // toolStripStatusFileName
            // 
            this.toolStripStatusFileName.Name = "toolStripStatusFileName";
            this.toolStripStatusFileName.Size = new System.Drawing.Size(19, 17);
            this.toolStripStatusFileName.Text = "...";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(43, 17);
            this.toolStripStatusLabel4.Text = "|Režim:";
            // 
            // toolStripMod
            // 
            this.toolStripMod.Name = "toolStripMod";
            this.toolStripMod.Size = new System.Drawing.Size(44, 17);
            this.toolStripMod.Text = "Editácia";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.BackColor = System.Drawing.Color.GreenYellow;
            this.toolStripStatusLabel3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(55, 17);
            this.toolStripStatusLabel3.Text = "|Riešenie:";
            // 
            // toolStripRiesenie
            // 
            this.toolStripRiesenie.BackColor = System.Drawing.Color.GreenYellow;
            this.toolStripRiesenie.Name = "toolStripRiesenie";
            this.toolStripRiesenie.Size = new System.Drawing.Size(19, 17);
            this.toolStripRiesenie.Text = "...";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(662, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hľadané";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(662, 405);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Vyriešené";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "*.8sm";
            this.openFileDialog1.Filter = "8smerovka (*.8sm)|*.8sm|All files (*.*)|*.*";
            this.openFileDialog1.Title = "Otvoriť súbor s 8smerovkou";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "*.8sm";
            this.saveFileDialog1.FileName = "default.8sm";
            this.saveFileDialog1.Filter = "8smerovka|*.8sm|All files|*.*";
            this.saveFileDialog1.Title = "Uložiť súbor s 8smerovkou";
            // 
            // hScrollBar1
            // 
            this.hScrollBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.hScrollBar1.Location = new System.Drawing.Point(12, 526);
            this.hScrollBar1.Name = "hScrollBar1";
            this.hScrollBar1.Size = new System.Drawing.Size(622, 16);
            this.hScrollBar1.TabIndex = 9;
            this.hScrollBar1.ValueChanged += new System.EventHandler(this.vScrollBar1_ValueChanged);
            // 
            // vScrollBar1
            // 
            this.vScrollBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.vScrollBar1.Location = new System.Drawing.Point(637, 27);
            this.vScrollBar1.Name = "vScrollBar1";
            this.vScrollBar1.Size = new System.Drawing.Size(16, 495);
            this.vScrollBar1.TabIndex = 10;
            this.vScrollBar1.ValueChanged += new System.EventHandler(this.vScrollBar1_ValueChanged);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.textBox1.Location = new System.Drawing.Point(0, 157);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(31, 32);
            this.textBox1.TabIndex = 13;
            this.textBox1.Visible = false;
            this.textBox1.Leave += new System.EventHandler(this.textBox1_Leave);
            this.textBox1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyUp);
            // 
            // textBoxAdd
            // 
            this.textBoxAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAdd.Location = new System.Drawing.Point(663, 383);
            this.textBoxAdd.Name = "textBoxAdd";
            this.textBoxAdd.Size = new System.Drawing.Size(88, 20);
            this.textBoxAdd.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(757, 382);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(23, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "^";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelN1
            // 
            this.labelN1.AutoSize = true;
            this.labelN1.Location = new System.Drawing.Point(7, 43);
            this.labelN1.Name = "labelN1";
            this.labelN1.Size = new System.Drawing.Size(73, 13);
            this.labelN1.TabIndex = 6;
            this.labelN1.Text = "Počet stĺpcov";
            this.labelN1.Visible = false;
            // 
            // textBoxPocx
            // 
            this.textBoxPocx.Location = new System.Drawing.Point(86, 40);
            this.textBoxPocx.Name = "textBoxPocx";
            this.textBoxPocx.Size = new System.Drawing.Size(35, 20);
            this.textBoxPocx.TabIndex = 7;
            this.textBoxPocx.Text = "10";
            this.textBoxPocx.Visible = false;
            // 
            // textBoxPocy
            // 
            this.textBoxPocy.Location = new System.Drawing.Point(86, 68);
            this.textBoxPocy.Name = "textBoxPocy";
            this.textBoxPocy.Size = new System.Drawing.Size(35, 20);
            this.textBoxPocy.TabIndex = 9;
            this.textBoxPocy.Text = "10";
            this.textBoxPocy.Visible = false;
            // 
            // labelN2
            // 
            this.labelN2.AutoSize = true;
            this.labelN2.Location = new System.Drawing.Point(7, 71);
            this.labelN2.Name = "labelN2";
            this.labelN2.Size = new System.Drawing.Size(73, 13);
            this.labelN2.TabIndex = 8;
            this.labelN2.Text = "Počet riadkov";
            this.labelN2.Visible = false;
            // 
            // labelN3
            // 
            this.labelN3.AutoSize = true;
            this.labelN3.Location = new System.Drawing.Point(7, 128);
            this.labelN3.Name = "labelN3";
            this.labelN3.Size = new System.Drawing.Size(221, 13);
            this.labelN3.TabIndex = 11;
            this.labelN3.Text = "Slova pridávajte cez editBox pod zoznamom. ";
            this.labelN3.Visible = false;
            // 
            // labelN4
            // 
            this.labelN4.AutoSize = true;
            this.labelN4.Location = new System.Drawing.Point(7, 141);
            this.labelN4.Name = "labelN4";
            this.labelN4.Size = new System.Drawing.Size(318, 13);
            this.labelN4.TabIndex = 12;
            this.labelN4.Text = "Odstrániť slovo možete označením slova a stlačením klávesy Del.";
            this.labelN4.Visible = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(86, 94);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 10;
            this.button2.Text = "&Vytvor";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 573);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.labelN4);
            this.Controls.Add(this.labelN3);
            this.Controls.Add(this.textBoxPocy);
            this.Controls.Add(this.labelN2);
            this.Controls.Add(this.textBoxPocx);
            this.Controls.Add(this.labelN1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxAdd);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.vScrollBar1);
            this.Controls.Add(this.hScrollBar1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.listBoxVyriesene);
            this.Controls.Add(this.listBoxNevyriesene);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crossword";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListBox listBoxNevyriesene;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ListBox listBoxVyriesene;
        private System.Windows.Forms.ToolStripMenuItem suborToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem načítajToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uložToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem koniecToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem riešiteľToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vyriešVšetkoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aktuálneSlovoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zrušRiešeniaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusFileName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem nováToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nováSieťToolStripMenuItem;
        private System.Windows.Forms.HScrollBar hScrollBar1;
        private System.Windows.Forms.VScrollBar vScrollBar1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel toolStripRiesenie;
        private System.Windows.Forms.ToolStripMenuItem exampleToolStripMenuItem;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBoxAdd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelN1;
        private System.Windows.Forms.TextBox textBoxPocx;
        private System.Windows.Forms.TextBox textBoxPocy;
        private System.Windows.Forms.Label labelN2;
        private System.Windows.Forms.Label labelN3;
        private System.Windows.Forms.Label labelN4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ToolStripMenuItem editáciaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lúštenieToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel toolStripMod;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}

