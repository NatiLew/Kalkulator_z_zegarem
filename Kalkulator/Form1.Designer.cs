namespace Kalkulator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtWynik = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDodaj = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnOdejmij = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnPomnoz = new Button();
            btnC = new Button();
            btn0 = new Button();
            btnRownaSie = new Button();
            btnPodziel = new Button();
            btnPrzecinek = new Button();
            pictureBoxZegar = new PictureBox();
            lblZegar = new Label();
            timerZegar = new System.Windows.Forms.Timer(components);
            cmbRodzajZegara = new ComboBox();
            cmbTarcza = new ComboBox();
            cmbMotyw = new ComboBox();
            lblRodzajZegara = new Label();
            lblWygladTarczy = new Label();
            lblMotyw = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxZegar).BeginInit();
            SuspendLayout();
            // 
            // txtWynik
            // 
            txtWynik.Font = new Font("Segoe UI", 20F);
            txtWynik.Location = new Point(56, 96);
            txtWynik.Name = "txtWynik";
            txtWynik.ReadOnly = true;
            txtWynik.Size = new Size(278, 52);
            txtWynik.TabIndex = 0;
            txtWynik.Text = "0";
            txtWynik.TextAlign = HorizontalAlignment.Right;
            // 
            // btn7
            // 
            btn7.Location = new Point(56, 155);
            btn7.Name = "btn7";
            btn7.Size = new Size(65, 55);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(127, 155);
            btn8.Name = "btn8";
            btn8.Size = new Size(65, 55);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn7_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(198, 155);
            btn9.Name = "btn9";
            btn9.Size = new Size(65, 55);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn7_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(269, 155);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(65, 55);
            btnDodaj.TabIndex = 4;
            btnDodaj.Text = "+";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(56, 216);
            btn4.Name = "btn4";
            btn4.Size = new Size(65, 55);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn7_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(127, 216);
            btn5.Name = "btn5";
            btn5.Size = new Size(65, 55);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn7_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(198, 216);
            btn6.Name = "btn6";
            btn6.Size = new Size(65, 55);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn7_Click;
            // 
            // btnOdejmij
            // 
            btnOdejmij.Location = new Point(269, 216);
            btnOdejmij.Name = "btnOdejmij";
            btnOdejmij.Size = new Size(65, 55);
            btnOdejmij.TabIndex = 8;
            btnOdejmij.Text = "-";
            btnOdejmij.UseVisualStyleBackColor = true;
            btnOdejmij.Click += btnDodaj_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(56, 277);
            btn1.Name = "btn1";
            btn1.Size = new Size(65, 55);
            btn1.TabIndex = 9;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn7_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(127, 277);
            btn2.Name = "btn2";
            btn2.Size = new Size(65, 55);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn7_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(198, 277);
            btn3.Name = "btn3";
            btn3.Size = new Size(65, 55);
            btn3.TabIndex = 11;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn7_Click;
            // 
            // btnPomnoz
            // 
            btnPomnoz.Location = new Point(269, 277);
            btnPomnoz.Name = "btnPomnoz";
            btnPomnoz.Size = new Size(65, 55);
            btnPomnoz.TabIndex = 12;
            btnPomnoz.Text = "*";
            btnPomnoz.UseVisualStyleBackColor = true;
            btnPomnoz.Click += btnDodaj_Click;
            // 
            // btnC
            // 
            btnC.Location = new Point(56, 338);
            btnC.Name = "btnC";
            btnC.Size = new Size(65, 55);
            btnC.TabIndex = 13;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(127, 338);
            btn0.Name = "btn0";
            btn0.Size = new Size(65, 55);
            btn0.TabIndex = 14;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn7_Click;
            // 
            // btnRownaSie
            // 
            btnRownaSie.Location = new Point(56, 399);
            btnRownaSie.Name = "btnRownaSie";
            btnRownaSie.Size = new Size(278, 55);
            btnRownaSie.TabIndex = 15;
            btnRownaSie.Text = "=";
            btnRownaSie.UseVisualStyleBackColor = true;
            btnRownaSie.Click += btnRownaSie_Click;
            // 
            // btnPodziel
            // 
            btnPodziel.Location = new Point(269, 338);
            btnPodziel.Name = "btnPodziel";
            btnPodziel.Size = new Size(65, 55);
            btnPodziel.TabIndex = 16;
            btnPodziel.Text = "/";
            btnPodziel.UseVisualStyleBackColor = true;
            btnPodziel.Click += btnDodaj_Click;
            // 
            // btnPrzecinek
            // 
            btnPrzecinek.Location = new Point(198, 338);
            btnPrzecinek.Name = "btnPrzecinek";
            btnPrzecinek.Size = new Size(65, 55);
            btnPrzecinek.TabIndex = 17;
            btnPrzecinek.Text = ",";
            btnPrzecinek.UseVisualStyleBackColor = true;
            btnPrzecinek.Click += btnPrzecinek_Click;
            // 
            // pictureBoxZegar
            // 
            pictureBoxZegar.BackColor = Color.White;
            pictureBoxZegar.Location = new Point(420, 155);
            pictureBoxZegar.Name = "pictureBoxZegar";
            pictureBoxZegar.Size = new Size(240, 240);
            pictureBoxZegar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxZegar.TabIndex = 18;
            pictureBoxZegar.TabStop = false;
            pictureBoxZegar.Paint += pictureBoxZegar_Paint;
            // 
            // lblZegar
            // 
            lblZegar.Font = new Font("Segoe UI", 22F);
            lblZegar.Location = new Point(404, 42);
            lblZegar.Name = "lblZegar";
            lblZegar.Size = new Size(270, 55);
            lblZegar.TabIndex = 19;
            lblZegar.Text = "00:00:00";
            lblZegar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerZegar
            // 
            timerZegar.Enabled = true;
            timerZegar.Interval = 1000;
            timerZegar.Tick += timerZegar_Tick;
            // 
            // cmbRodzajZegara
            // 
            cmbRodzajZegara.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRodzajZegara.FormattingEnabled = true;
            cmbRodzajZegara.Items.AddRange(new object[] { "Cyfrowy", "Analogowy" });
            cmbRodzajZegara.Location = new Point(420, 120);
            cmbRodzajZegara.Name = "cmbRodzajZegara";
            cmbRodzajZegara.Size = new Size(240, 28);
            cmbRodzajZegara.TabIndex = 20;
            cmbRodzajZegara.SelectedIndexChanged += cmbRodzajZegara_SelectedIndexChanged;
            // 
            // cmbTarcza
            // 
            cmbTarcza.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTarcza.FormattingEnabled = true;
            cmbTarcza.Items.AddRange(new object[] { "Klasyczna", "Nowoczesna", "Inna..." });
            cmbTarcza.Location = new Point(420, 426);
            cmbTarcza.Name = "cmbTarcza";
            cmbTarcza.Size = new Size(240, 28);
            cmbTarcza.TabIndex = 21;
            cmbTarcza.SelectedIndexChanged += cmbTarcza_SelectedIndexChanged;
            // 
            // cmbMotyw
            // 
            cmbMotyw.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMotyw.FormattingEnabled = true;
            cmbMotyw.Items.AddRange(new object[] { "Pistacjowy", "Lawendowy", "Brzoskwiniowy" });
            cmbMotyw.Location = new Point(56, 42);
            cmbMotyw.Name = "cmbMotyw";
            cmbMotyw.Size = new Size(240, 28);
            cmbMotyw.TabIndex = 22;
            cmbMotyw.SelectedIndexChanged += cmbMotyw_SelectedIndexChanged;
            // 
            // lblRodzajZegara
            // 
            lblRodzajZegara.AutoSize = true;
            lblRodzajZegara.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblRodzajZegara.Location = new Point(420, 97);
            lblRodzajZegara.Name = "lblRodzajZegara";
            lblRodzajZegara.Size = new Size(115, 20);
            lblRodzajZegara.TabIndex = 23;
            lblRodzajZegara.Text = "Rodzaj zegara:";
            // 
            // lblWygladTarczy
            // 
            lblWygladTarczy.AutoSize = true;
            lblWygladTarczy.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblWygladTarczy.Location = new Point(420, 403);
            lblWygladTarczy.Name = "lblWygladTarczy";
            lblWygladTarczy.Size = new Size(116, 20);
            lblWygladTarczy.TabIndex = 24;
            lblWygladTarczy.Text = "Wygląd tarczy:";
            // 
            // lblMotyw
            // 
            lblMotyw.AutoSize = true;
            lblMotyw.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblMotyw.Location = new Point(56, 19);
            lblMotyw.Name = "lblMotyw";
            lblMotyw.Size = new Size(171, 20);
            lblMotyw.TabIndex = 25;
            lblMotyw.Text = "Motyw kolorystyczny:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 553);
            Controls.Add(lblMotyw);
            Controls.Add(lblWygladTarczy);
            Controls.Add(lblRodzajZegara);
            Controls.Add(cmbMotyw);
            Controls.Add(cmbTarcza);
            Controls.Add(cmbRodzajZegara);
            Controls.Add(lblZegar);
            Controls.Add(pictureBoxZegar);
            Controls.Add(btnPrzecinek);
            Controls.Add(btnPodziel);
            Controls.Add(btnRownaSie);
            Controls.Add(btn0);
            Controls.Add(btnC);
            Controls.Add(btnPomnoz);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnOdejmij);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnDodaj);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtWynik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kalkulator z zegarem";
            KeyPress += Form1_KeyPress;
            ((System.ComponentModel.ISupportInitialize)pictureBoxZegar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtWynik;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnDodaj;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnOdejmij;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnPomnoz;
        private Button btnC;
        private Button btn0;
        private Button btnRownaSie;
        private Button btnPodziel;
        private Button btnPrzecinek;
        private PictureBox pictureBoxZegar;
        private Label lblZegar;
        private System.Windows.Forms.Timer timerZegar;
        private ComboBox cmbRodzajZegara;
        private ComboBox cmbTarcza;
        private ComboBox cmbMotyw;
        private Label lblRodzajZegara;
        private Label lblWygladTarczy;
        private Label lblMotyw;
    }
}
