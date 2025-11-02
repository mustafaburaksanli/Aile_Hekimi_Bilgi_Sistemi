namespace MHRS
{
    partial class FaturaListe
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            hastaBindingSource = new BindingSource(components);
            txtHastaSoyad = new Guna.UI2.WinForms.Guna2TextBox();
            btnAra = new Guna.UI2.WinForms.Guna2Button();
            guna2DataGridView1 = new Guna.UI2.WinForms.Guna2DataGridView();
            btnGeri = new Guna.UI2.WinForms.Guna2Button();
            txtHastaAd = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)hastaBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)guna2DataGridView1).BeginInit();
            SuspendLayout();
            // 
            // hastaBindingSource
            // 
            hastaBindingSource.DataSource = typeof(Model.Hasta.Hasta);
            // 
            // txtHastaSoyad
            // 
            txtHastaSoyad.BorderRadius = 15;
            txtHastaSoyad.CustomizableEdges = customizableEdges1;
            txtHastaSoyad.DefaultText = "";
            txtHastaSoyad.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtHastaSoyad.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtHastaSoyad.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtHastaSoyad.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtHastaSoyad.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHastaSoyad.Font = new Font("Segoe UI", 9F);
            txtHastaSoyad.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHastaSoyad.Location = new Point(241, 34);
            txtHastaSoyad.Name = "txtHastaSoyad";
            txtHastaSoyad.PasswordChar = '\0';
            txtHastaSoyad.PlaceholderText = "";
            txtHastaSoyad.SelectedText = "";
            txtHastaSoyad.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtHastaSoyad.Size = new Size(206, 34);
            txtHastaSoyad.TabIndex = 2;
            // 
            // btnAra
            // 
            btnAra.BorderRadius = 15;
            btnAra.CustomizableEdges = customizableEdges3;
            btnAra.DisabledState.BorderColor = Color.DarkGray;
            btnAra.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAra.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAra.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAra.Font = new Font("Segoe UI", 9F);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(507, 34);
            btnAra.Name = "btnAra";
            btnAra.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAra.Size = new Size(93, 34);
            btnAra.TabIndex = 3;
            btnAra.Text = "Ara";
            btnAra.Click += btnAra_Click;
            // 
            // guna2DataGridView1
            // 
            guna2DataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.White;
            guna2DataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            guna2DataGridView1.ColumnHeadersHeight = 17;
            guna2DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            guna2DataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            guna2DataGridView1.GridColor = Color.FromArgb(231, 229, 255);
            guna2DataGridView1.Location = new Point(12, 102);
            guna2DataGridView1.Name = "guna2DataGridView1";
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.Size = new Size(732, 314);
            guna2DataGridView1.TabIndex = 8;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.Font = null;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            guna2DataGridView1.ThemeStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            guna2DataGridView1.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            guna2DataGridView1.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            guna2DataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            guna2DataGridView1.ThemeStyle.HeaderStyle.Height = 17;
            guna2DataGridView1.ThemeStyle.ReadOnly = false;
            guna2DataGridView1.ThemeStyle.RowsStyle.BackColor = Color.White;
            guna2DataGridView1.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            guna2DataGridView1.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            guna2DataGridView1.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            guna2DataGridView1.ThemeStyle.RowsStyle.Height = 25;
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            guna2DataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            guna2DataGridView1.CellContentClick += guna2DataGridView1_CellContentClick;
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
            btnGeri.Location = new Point(617, 34);
            btnGeri.Name = "btnGeri";
            btnGeri.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnGeri.Size = new Size(95, 34);
            btnGeri.TabIndex = 4;
            btnGeri.Text = "Geri Dön";
            btnGeri.Click += btnGeri_Click;
            // 
            // txtHastaAd
            // 
            txtHastaAd.AccessibleDescription = "";
            txtHastaAd.AccessibleName = "";
            txtHastaAd.BorderRadius = 15;
            txtHastaAd.CustomizableEdges = customizableEdges7;
            txtHastaAd.DefaultText = "";
            txtHastaAd.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtHastaAd.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtHastaAd.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtHastaAd.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtHastaAd.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHastaAd.Font = new Font("Segoe UI", 9F);
            txtHastaAd.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtHastaAd.Location = new Point(12, 34);
            txtHastaAd.Name = "txtHastaAd";
            txtHastaAd.PasswordChar = '\0';
            txtHastaAd.PlaceholderText = "";
            txtHastaAd.SelectedText = "";
            txtHastaAd.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtHastaAd.Size = new Size(191, 34);
            txtHastaAd.TabIndex = 1;
            txtHastaAd.Tag = "";
            // 
            // FaturaListe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(747, 419);
            Controls.Add(btnGeri);
            Controls.Add(txtHastaSoyad);
            Controls.Add(btnAra);
            Controls.Add(txtHastaAd);
            Controls.Add(guna2DataGridView1);
            Name = "FaturaListe";
            Text = "FaturaListe";
            Load += FaturaListe_Load;
            ((System.ComponentModel.ISupportInitialize)hastaBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)guna2DataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource hastaBindingSource;
        private Guna.UI2.WinForms.Guna2TextBox txtHastaSoyad;
        private Guna.UI2.WinForms.Guna2Button btnAra;
        private Guna.UI2.WinForms.Guna2DataGridView guna2DataGridView1;
        private Guna.UI2.WinForms.Guna2Button btnGeri;
        private Guna.UI2.WinForms.Guna2TextBox txtHastaAd;
    }
}