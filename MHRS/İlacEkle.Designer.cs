namespace MHRS
{
    partial class İlacEkle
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtİlac = new Guna.UI2.WinForms.Guna2TextBox();
            btnEkle = new Guna.UI2.WinForms.Guna2Button();
            btnGeri = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // txtİlac
            // 
            txtİlac.BorderRadius = 15;
            txtİlac.CustomizableEdges = customizableEdges1;
            txtİlac.DefaultText = "";
            txtİlac.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtİlac.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtİlac.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtİlac.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtİlac.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtİlac.Font = new Font("Segoe UI", 9F);
            txtİlac.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtİlac.Location = new Point(31, 53);
            txtİlac.MaxLength = 100;
            txtİlac.Name = "txtİlac";
            txtİlac.PasswordChar = '\0';
            txtİlac.PlaceholderText = "";
            txtİlac.SelectedText = "";
            txtİlac.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtİlac.Size = new Size(200, 36);
            txtİlac.TabIndex = 1;
            // 
            // btnEkle
            // 
            btnEkle.BorderRadius = 15;
            btnEkle.CustomizableEdges = customizableEdges3;
            btnEkle.DisabledState.BorderColor = Color.DarkGray;
            btnEkle.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEkle.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEkle.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEkle.Font = new Font("Segoe UI", 9F);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(119, 126);
            btnEkle.Name = "btnEkle";
            btnEkle.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnEkle.Size = new Size(112, 33);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGeri
            // 
            btnGeri.BorderRadius = 15;
            btnGeri.CustomizableEdges = customizableEdges5;
            btnGeri.DisabledState.BorderColor = Color.DarkGray;
            btnGeri.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGeri.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGeri.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGeri.Font = new Font("Segoe UI", 9F);
            btnGeri.ForeColor = Color.White;
            btnGeri.ImeMode = ImeMode.NoControl;
            btnGeri.Location = new Point(12, 126);
            btnGeri.Name = "btnGeri";
            btnGeri.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnGeri.Size = new Size(91, 33);
            btnGeri.TabIndex = 3;
            btnGeri.Text = "Geri Dön";
            btnGeri.Click += btnGeri_Click;
            // 
            // İlacEkle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(234, 162);
            Controls.Add(btnGeri);
            Controls.Add(btnEkle);
            Controls.Add(txtİlac);
            Name = "İlacEkle";
            Text = "İlacEkle";
            Load += İlacEkle_Load;
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtİlac;
        private Guna.UI2.WinForms.Guna2Button btnEkle;
        private Guna.UI2.WinForms.Guna2Button btnGeri;
    }
}