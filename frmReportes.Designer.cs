namespace GimSirick
{
    partial class frmReportes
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
            lblRecaudadoMes = new Label();
            lblSociosAlDia = new Label();
            lblSociosVencidos = new Label();
            pnlRecaudacion = new Panel();
            pnlPlanes = new Panel();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblRecaudadoMes
            // 
            lblRecaudadoMes.AutoSize = true;
            lblRecaudadoMes.Font = new Font("Segoe UI", 14F);
            lblRecaudadoMes.Location = new Point(12, 9);
            lblRecaudadoMes.Name = "lblRecaudadoMes";
            lblRecaudadoMes.Size = new Size(192, 25);
            lblRecaudadoMes.TabIndex = 0;
            lblRecaudadoMes.Text = "Recaudado este mes: ";
            // 
            // lblSociosAlDia
            // 
            lblSociosAlDia.AutoSize = true;
            lblSociosAlDia.Font = new Font("Segoe UI", 14F);
            lblSociosAlDia.Location = new Point(291, 9);
            lblSociosAlDia.Name = "lblSociosAlDia";
            lblSociosAlDia.Size = new Size(121, 25);
            lblSociosAlDia.TabIndex = 1;
            lblSociosAlDia.Text = "Socios al dia:";
            // 
            // lblSociosVencidos
            // 
            lblSociosVencidos.AutoSize = true;
            lblSociosVencidos.Font = new Font("Segoe UI", 14F);
            lblSociosVencidos.Location = new Point(523, 9);
            lblSociosVencidos.Name = "lblSociosVencidos";
            lblSociosVencidos.Size = new Size(187, 25);
            lblSociosVencidos.TabIndex = 2;
            lblSociosVencidos.Text = "Vencidos o Sin pago:";
            // 
            // pnlRecaudacion
            // 
            pnlRecaudacion.Location = new Point(12, 98);
            pnlRecaudacion.Name = "pnlRecaudacion";
            pnlRecaudacion.Size = new Size(400, 330);
            pnlRecaudacion.TabIndex = 3;
            // 
            // pnlPlanes
            // 
            pnlPlanes.Location = new Point(432, 98);
            pnlPlanes.Name = "pnlPlanes";
            pnlPlanes.Size = new Size(300, 330);
            pnlPlanes.TabIndex = 4;
            // 
            // btnVolver
            // 
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(657, 446);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(75, 23);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // frmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(744, 481);
            Controls.Add(btnVolver);
            Controls.Add(pnlPlanes);
            Controls.Add(pnlRecaudacion);
            Controls.Add(lblSociosVencidos);
            Controls.Add(lblSociosAlDia);
            Controls.Add(lblRecaudadoMes);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reportes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRecaudadoMes;
        private Label lblSociosAlDia;
        private Label lblSociosVencidos;
        private Panel pnlRecaudacion;
        private Panel pnlPlanes;
        private Button btnVolver;
    }
}