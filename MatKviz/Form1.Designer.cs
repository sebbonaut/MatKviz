namespace MatKviz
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
            this.components = new System.ComponentModel.Container();
            this.labelaVrijeme = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelaPrviPribrojnik = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelaDrugiPribrojnik = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.zbroj = new System.Windows.Forms.NumericUpDown();
            this.razlika = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.labelaUmanjitelj = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelaUmanjenik = new System.Windows.Forms.Label();
            this.umnožak = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.labelaDrugiFaktor = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.labelaPrviFaktor = new System.Windows.Forms.Label();
            this.kvocijent = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.labelaDjelitelj = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.labelaDjeljenik = new System.Windows.Forms.Label();
            this.gumbPočetak = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.zbroj)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.razlika)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.umnožak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kvocijent)).BeginInit();
            this.SuspendLayout();
            // 
            // labelaVrijeme
            // 
            this.labelaVrijeme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelaVrijeme.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaVrijeme.Location = new System.Drawing.Point(270, 9);
            this.labelaVrijeme.Name = "labelaVrijeme";
            this.labelaVrijeme.Size = new System.Drawing.Size(200, 30);
            this.labelaVrijeme.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Preostalo vrijeme";
            // 
            // labelaPrviPribrojnik
            // 
            this.labelaPrviPribrojnik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaPrviPribrojnik.Location = new System.Drawing.Point(50, 61);
            this.labelaPrviPribrojnik.Name = "labelaPrviPribrojnik";
            this.labelaPrviPribrojnik.Size = new System.Drawing.Size(60, 50);
            this.labelaPrviPribrojnik.TabIndex = 2;
            this.labelaPrviPribrojnik.Text = "?";
            this.labelaPrviPribrojnik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(116, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 50);
            this.label3.TabIndex = 3;
            this.label3.Text = "+";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaDrugiPribrojnik
            // 
            this.labelaDrugiPribrojnik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaDrugiPribrojnik.Location = new System.Drawing.Point(182, 61);
            this.labelaDrugiPribrojnik.Name = "labelaDrugiPribrojnik";
            this.labelaDrugiPribrojnik.Size = new System.Drawing.Size(60, 50);
            this.labelaDrugiPribrojnik.TabIndex = 4;
            this.labelaDrugiPribrojnik.Text = "?";
            this.labelaDrugiPribrojnik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(248, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 50);
            this.label5.TabIndex = 5;
            this.label5.Text = "=";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // zbroj
            // 
            this.zbroj.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zbroj.Location = new System.Drawing.Point(329, 66);
            this.zbroj.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.zbroj.Name = "zbroj";
            this.zbroj.Size = new System.Drawing.Size(100, 41);
            this.zbroj.TabIndex = 1;
            this.zbroj.ValueChanged += new System.EventHandler(this.zbroj_ValueChanged);
            this.zbroj.Enter += new System.EventHandler(this.unosEnter);
            // 
            // razlika
            // 
            this.razlika.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.razlika.Location = new System.Drawing.Point(329, 124);
            this.razlika.Name = "razlika";
            this.razlika.Size = new System.Drawing.Size(100, 41);
            this.razlika.TabIndex = 2;
            this.razlika.ValueChanged += new System.EventHandler(this.razlika_ValueChanged);
            this.razlika.Enter += new System.EventHandler(this.unosEnter);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(248, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 50);
            this.label2.TabIndex = 10;
            this.label2.Text = "=";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaUmanjitelj
            // 
            this.labelaUmanjitelj.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaUmanjitelj.Location = new System.Drawing.Point(182, 119);
            this.labelaUmanjitelj.Name = "labelaUmanjitelj";
            this.labelaUmanjitelj.Size = new System.Drawing.Size(60, 50);
            this.labelaUmanjitelj.TabIndex = 9;
            this.labelaUmanjitelj.Text = "?";
            this.labelaUmanjitelj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(116, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 50);
            this.label6.TabIndex = 8;
            this.label6.Text = "-";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaUmanjenik
            // 
            this.labelaUmanjenik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaUmanjenik.Location = new System.Drawing.Point(50, 119);
            this.labelaUmanjenik.Name = "labelaUmanjenik";
            this.labelaUmanjenik.Size = new System.Drawing.Size(60, 50);
            this.labelaUmanjenik.TabIndex = 7;
            this.labelaUmanjenik.Text = "?";
            this.labelaUmanjenik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // umnožak
            // 
            this.umnožak.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.umnožak.Location = new System.Drawing.Point(329, 184);
            this.umnožak.Name = "umnožak";
            this.umnožak.Size = new System.Drawing.Size(100, 41);
            this.umnožak.TabIndex = 3;
            this.umnožak.ValueChanged += new System.EventHandler(this.umnožak_ValueChanged);
            this.umnožak.Enter += new System.EventHandler(this.unosEnter);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(248, 179);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 50);
            this.label8.TabIndex = 15;
            this.label8.Text = "=";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaDrugiFaktor
            // 
            this.labelaDrugiFaktor.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaDrugiFaktor.Location = new System.Drawing.Point(182, 179);
            this.labelaDrugiFaktor.Name = "labelaDrugiFaktor";
            this.labelaDrugiFaktor.Size = new System.Drawing.Size(60, 50);
            this.labelaDrugiFaktor.TabIndex = 14;
            this.labelaDrugiFaktor.Text = "?";
            this.labelaDrugiFaktor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(116, 179);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(60, 50);
            this.label10.TabIndex = 13;
            this.label10.Text = "*";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaPrviFaktor
            // 
            this.labelaPrviFaktor.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaPrviFaktor.Location = new System.Drawing.Point(50, 179);
            this.labelaPrviFaktor.Name = "labelaPrviFaktor";
            this.labelaPrviFaktor.Size = new System.Drawing.Size(60, 50);
            this.labelaPrviFaktor.TabIndex = 12;
            this.labelaPrviFaktor.Text = "?";
            this.labelaPrviFaktor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kvocijent
            // 
            this.kvocijent.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kvocijent.Location = new System.Drawing.Point(329, 243);
            this.kvocijent.Name = "kvocijent";
            this.kvocijent.Size = new System.Drawing.Size(100, 41);
            this.kvocijent.TabIndex = 4;
            this.kvocijent.ValueChanged += new System.EventHandler(this.kvocijent_ValueChanged);
            this.kvocijent.Enter += new System.EventHandler(this.unosEnter);
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(248, 238);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(60, 50);
            this.label12.TabIndex = 20;
            this.label12.Text = "=";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaDjelitelj
            // 
            this.labelaDjelitelj.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaDjelitelj.Location = new System.Drawing.Point(182, 238);
            this.labelaDjelitelj.Name = "labelaDjelitelj";
            this.labelaDjelitelj.Size = new System.Drawing.Size(60, 50);
            this.labelaDjelitelj.TabIndex = 19;
            this.labelaDjelitelj.Text = "?";
            this.labelaDjelitelj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(116, 238);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 50);
            this.label14.TabIndex = 18;
            this.label14.Text = ":";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelaDjeljenik
            // 
            this.labelaDjeljenik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelaDjeljenik.Location = new System.Drawing.Point(50, 238);
            this.labelaDjeljenik.Name = "labelaDjeljenik";
            this.labelaDjeljenik.Size = new System.Drawing.Size(60, 50);
            this.labelaDjeljenik.TabIndex = 17;
            this.labelaDjeljenik.Text = "?";
            this.labelaDjeljenik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gumbPočetak
            // 
            this.gumbPočetak.AutoSize = true;
            this.gumbPočetak.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gumbPočetak.Location = new System.Drawing.Point(156, 305);
            this.gumbPočetak.Name = "gumbPočetak";
            this.gumbPočetak.Size = new System.Drawing.Size(161, 39);
            this.gumbPočetak.TabIndex = 0;
            this.gumbPočetak.Text = "Započni kviz!";
            this.gumbPočetak.UseVisualStyleBackColor = true;
            this.gumbPočetak.Click += new System.EventHandler(this.gumbPočetak_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 353);
            this.Controls.Add(this.gumbPočetak);
            this.Controls.Add(this.kvocijent);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.labelaDjelitelj);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.labelaDjeljenik);
            this.Controls.Add(this.umnožak);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.labelaDrugiFaktor);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.labelaPrviFaktor);
            this.Controls.Add(this.razlika);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelaUmanjitelj);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.labelaUmanjenik);
            this.Controls.Add(this.zbroj);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.labelaDrugiPribrojnik);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelaPrviPribrojnik);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelaVrijeme);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Matematički kviz";
            ((System.ComponentModel.ISupportInitialize)(this.zbroj)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.razlika)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.umnožak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kvocijent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelaVrijeme;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelaPrviPribrojnik;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelaDrugiPribrojnik;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown zbroj;
        private System.Windows.Forms.NumericUpDown razlika;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelaUmanjitelj;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelaUmanjenik;
        private System.Windows.Forms.NumericUpDown umnožak;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label labelaDrugiFaktor;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label labelaPrviFaktor;
        private System.Windows.Forms.NumericUpDown kvocijent;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label labelaDjelitelj;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label labelaDjeljenik;
        private System.Windows.Forms.Button gumbPočetak;
        private System.Windows.Forms.Timer timer1;
    }
}

