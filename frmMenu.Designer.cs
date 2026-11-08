namespace GimSirick
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            pnlEncabezado = new Panel();
            lblUsuario = new Label();
            lblTitulo = new Label();
            pnlPie = new Panel();
            btnCerrarSesion = new Button();
            flpBotones = new FlowLayoutPanel();
            btnSocios = new Button();
            btnPagos = new Button();
            btnIngreso = new Button();
            btnPlanes = new Button();
            btnUsuarios = new Button();
            btnReportes = new Button();
            pnlEncabezado.SuspendLayout();
            pnlPie.SuspendLayout();
            flpBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(lblUsuario);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Margin = new Padding(3, 2, 3, 2);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Padding = new Padding(13, 0, 13, 0);
            pnlEncabezado.Size = new Size(439, 41);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = Color.Gray;
            lblUsuario.Location = new Point(372, 7);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = SystemColors.ButtonFace;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(95, 25);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Gimnasio";
            // 
            // pnlPie
            // 
            pnlPie.Controls.Add(btnCerrarSesion);
            pnlPie.Dock = DockStyle.Bottom;
            pnlPie.Location = new Point(0, 239);
            pnlPie.Margin = new Padding(3, 2, 3, 2);
            pnlPie.Name = "pnlPie";
            pnlPie.Padding = new Padding(13, 0, 13, 0);
            pnlPie.Size = new Size(439, 41);
            pnlPie.TabIndex = 1;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.BackColor = Color.Black;
            btnCerrarSesion.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.ForeColor = SystemColors.ButtonHighlight;
            btnCerrarSesion.Location = new Point(298, 8);
            btnCerrarSesion.Margin = new Padding(3, 2, 3, 2);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(114, 24);
            btnCerrarSesion.TabIndex = 0;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // flpBotones
            // 
            flpBotones.Controls.Add(btnSocios);
            flpBotones.Controls.Add(btnPagos);
            flpBotones.Controls.Add(btnIngreso);
            flpBotones.Controls.Add(btnPlanes);
            flpBotones.Controls.Add(btnUsuarios);
            flpBotones.Controls.Add(btnReportes);
            flpBotones.Dock = DockStyle.Fill;
            flpBotones.Location = new Point(0, 41);
            flpBotones.Margin = new Padding(3, 2, 3, 2);
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(18, 11, 18, 11);
            flpBotones.Size = new Size(439, 198);
            flpBotones.TabIndex = 2;
            // 
            // btnSocios
            // 
            btnSocios.BackColor = Color.FromArgb(64, 64, 64);
            btnSocios.Cursor = Cursors.Hand;
            btnSocios.FlatAppearance.MouseOverBackColor = Color.Black;
            btnSocios.FlatStyle = FlatStyle.Flat;
            btnSocios.ForeColor = SystemColors.ButtonHighlight;
            btnSocios.Image = (Image)resources.GetObject("btnSocios.Image");
            btnSocios.Location = new Point(23, 15);
            btnSocios.Margin = new Padding(5, 4, 5, 4);
            btnSocios.Name = "btnSocios";
            btnSocios.Size = new Size(118, 75);
            btnSocios.TabIndex = 0;
            btnSocios.Text = "Socios";
            btnSocios.TextImageRelation = TextImageRelation.ImageAboveText;
            btnSocios.UseVisualStyleBackColor = false;
            btnSocios.Click += btnSocios_Click;
            // 
            // btnPagos
            // 
            btnPagos.BackColor = Color.FromArgb(64, 64, 64);
            btnPagos.Cursor = Cursors.Hand;
            btnPagos.FlatAppearance.MouseOverBackColor = Color.Black;
            btnPagos.FlatStyle = FlatStyle.Flat;
            btnPagos.ForeColor = SystemColors.ButtonHighlight;
            btnPagos.Image = (Image)resources.GetObject("btnPagos.Image");
            btnPagos.Location = new Point(151, 15);
            btnPagos.Margin = new Padding(5, 4, 5, 4);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(118, 75);
            btnPagos.TabIndex = 1;
            btnPagos.Text = "Pagos";
            btnPagos.TextImageRelation = TextImageRelation.ImageAboveText;
            btnPagos.UseVisualStyleBackColor = false;
            btnPagos.Click += btnPagos_Click;
            // 
            // btnIngreso
            // 
            btnIngreso.BackColor = Color.FromArgb(64, 64, 64);
            btnIngreso.Cursor = Cursors.Hand;
            btnIngreso.FlatAppearance.MouseOverBackColor = Color.Black;
            btnIngreso.FlatStyle = FlatStyle.Flat;
            btnIngreso.ForeColor = SystemColors.ButtonHighlight;
            btnIngreso.Image = (Image)resources.GetObject("btnIngreso.Image");
            btnIngreso.Location = new Point(279, 15);
            btnIngreso.Margin = new Padding(5, 4, 5, 4);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Size = new Size(118, 75);
            btnIngreso.TabIndex = 2;
            btnIngreso.Text = "Ingreso";
            btnIngreso.TextImageRelation = TextImageRelation.ImageAboveText;
            btnIngreso.UseVisualStyleBackColor = false;
            btnIngreso.Click += btnIngreso_Click;
            // 
            // btnPlanes
            // 
            btnPlanes.BackColor = Color.FromArgb(64, 64, 64);
            btnPlanes.Cursor = Cursors.Hand;
            btnPlanes.FlatAppearance.MouseOverBackColor = Color.Black;
            btnPlanes.FlatStyle = FlatStyle.Flat;
            btnPlanes.ForeColor = SystemColors.ButtonHighlight;
            btnPlanes.Image = (Image)resources.GetObject("btnPlanes.Image");
            btnPlanes.Location = new Point(23, 98);
            btnPlanes.Margin = new Padding(5, 4, 5, 4);
            btnPlanes.Name = "btnPlanes";
            btnPlanes.Size = new Size(118, 75);
            btnPlanes.TabIndex = 3;
            btnPlanes.Text = "Planes";
            btnPlanes.TextImageRelation = TextImageRelation.ImageAboveText;
            btnPlanes.UseVisualStyleBackColor = false;
            btnPlanes.Click += btnPlanes_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.BackColor = Color.FromArgb(64, 64, 64);
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.FlatAppearance.MouseOverBackColor = Color.Black;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.ForeColor = SystemColors.ButtonHighlight;
            btnUsuarios.Image = (Image)resources.GetObject("btnUsuarios.Image");
            btnUsuarios.Location = new Point(151, 98);
            btnUsuarios.Margin = new Padding(5, 4, 5, 4);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(118, 75);
            btnUsuarios.TabIndex = 4;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.TextImageRelation = TextImageRelation.ImageAboveText;
            btnUsuarios.UseVisualStyleBackColor = false;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(64, 64, 64);
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatAppearance.MouseOverBackColor = Color.Black;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.ForeColor = SystemColors.ButtonHighlight;
            btnReportes.Image = (Image)resources.GetObject("btnReportes.Image");
            btnReportes.Location = new Point(279, 98);
            btnReportes.Margin = new Padding(5, 4, 5, 4);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(118, 75);
            btnReportes.TabIndex = 5;
            btnReportes.Text = "Reportes";
            btnReportes.TextImageRelation = TextImageRelation.ImageAboveText;
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(439, 280);
            Controls.Add(flpBotones);
            Controls.Add(pnlPie);
            Controls.Add(pnlEncabezado);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú Principal";
            Load += frmMenu_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlPie.ResumeLayout(false);
            flpBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblUsuario;
        private Label lblTitulo;
        private Panel pnlPie;
        private Button btnCerrarSesion;
        private FlowLayoutPanel flpBotones;
        private Button btnSocios;
        private Button btnPagos;
        private Button btnIngreso;
        private Button btnPlanes;
        private Button btnUsuarios;
        private Button btnReportes;
    }
}