namespace YMH219_FlappyBird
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pbKus = new PictureBox();
            pbBoruUst2 = new PictureBox();
            pbBoruUst1 = new PictureBox();
            pbBoruAlt1 = new PictureBox();
            pbBoruAlt2 = new PictureBox();
            pbZemin = new PictureBox();
            lblSkor = new Label();
            lblMesaj = new Label();
            btnYenidenBaslat = new Button();
            tmrOyun = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbKus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).BeginInit();
            SuspendLayout();
            // 
            // pbKus
            // 
            pbKus.BackColor = SystemColors.ActiveCaption;
            pbKus.Image = (Image)resources.GetObject("pbKus.Image");
            pbKus.Location = new Point(105, 252);
            pbKus.Name = "pbKus";
            pbKus.Size = new Size(50, 39);
            pbKus.SizeMode = PictureBoxSizeMode.StretchImage;
            pbKus.TabIndex = 0;
            pbKus.TabStop = false;
            // 
            // pbBoruUst2
            // 
            pbBoruUst2.Image = (Image)resources.GetObject("pbBoruUst2.Image");
            pbBoruUst2.Location = new Point(511, 2);
            pbBoruUst2.Name = "pbBoruUst2";
            pbBoruUst2.Size = new Size(89, 216);
            pbBoruUst2.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBoruUst2.TabIndex = 1;
            pbBoruUst2.TabStop = false;
            // 
            // pbBoruUst1
            // 
            pbBoruUst1.BackColor = SystemColors.ActiveCaption;
            pbBoruUst1.Image = (Image)resources.GetObject("pbBoruUst1.Image");
            pbBoruUst1.Location = new Point(257, 2);
            pbBoruUst1.Name = "pbBoruUst1";
            pbBoruUst1.Size = new Size(89, 216);
            pbBoruUst1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBoruUst1.TabIndex = 2;
            pbBoruUst1.TabStop = false;
            // 
            // pbBoruAlt1
            // 
            pbBoruAlt1.Image = (Image)resources.GetObject("pbBoruAlt1.Image");
            pbBoruAlt1.Location = new Point(257, 338);
            pbBoruAlt1.Name = "pbBoruAlt1";
            pbBoruAlt1.Size = new Size(89, 224);
            pbBoruAlt1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBoruAlt1.TabIndex = 3;
            pbBoruAlt1.TabStop = false;
            // 
            // pbBoruAlt2
            // 
            pbBoruAlt2.Image = (Image)resources.GetObject("pbBoruAlt2.Image");
            pbBoruAlt2.Location = new Point(511, 346);
            pbBoruAlt2.Name = "pbBoruAlt2";
            pbBoruAlt2.Size = new Size(89, 216);
            pbBoruAlt2.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBoruAlt2.TabIndex = 4;
            pbBoruAlt2.TabStop = false;
            // 
            // pbZemin
            // 
            pbZemin.BackColor = Color.FromArgb(0, 192, 0);
            pbZemin.Location = new Point(-1, 527);
            pbZemin.Name = "pbZemin";
            pbZemin.Size = new Size(673, 35);
            pbZemin.TabIndex = 5;
            pbZemin.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.BackColor = Color.WhiteSmoke;
            lblSkor.Location = new Point(22, 22);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(44, 15);
            lblSkor.TabIndex = 6;
            lblSkor.Text = "SKOR:0";
            // 
            // lblMesaj
            // 
            lblMesaj.AutoSize = true;
            lblMesaj.Location = new Point(22, 324);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(197, 15);
            lblMesaj.TabIndex = 7;
            lblMesaj.Text = "Başlamak için SPACE tuşuna basınız.";
            // 
            // btnYenidenBaslat
            // 
            btnYenidenBaslat.Location = new Point(93, 358);
            btnYenidenBaslat.Name = "btnYenidenBaslat";
            btnYenidenBaslat.Size = new Size(75, 23);
            btnYenidenBaslat.TabIndex = 8;
            btnYenidenBaslat.Text = "Yeniden Başlat";
            btnYenidenBaslat.UseVisualStyleBackColor = true;
            btnYenidenBaslat.Visible = false;
            btnYenidenBaslat.Click += btnYenidenBaslat_Click;
            // 
            // tmrOyun
            // 
            tmrOyun.Interval = 20;
            tmrOyun.Tick += tmrOyun_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(784, 561);
            Controls.Add(btnYenidenBaslat);
            Controls.Add(lblMesaj);
            Controls.Add(lblSkor);
            Controls.Add(pbZemin);
            Controls.Add(pbBoruAlt2);
            Controls.Add(pbBoruAlt1);
            Controls.Add(pbBoruUst1);
            Controls.Add(pbBoruUst2);
            Controls.Add(pbKus);
            KeyPreview = true;
            Name = "Form1";
            Text = "YMH219 - Flappy Bird";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pbKus).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruUst1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBoruAlt2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbKus;
        private PictureBox pbBoruUst1;
        private PictureBox pbBoruUst2;
        private PictureBox pbBoruAlt1;
        private PictureBox pbBoruAlt2;
        private PictureBox pbZemin;
        private Label lblSkor;
        private Label lblMesaj;
        private Button btnYenidenBaslat;
        private System.Windows.Forms.Timer tmrOyun;
    }
}
