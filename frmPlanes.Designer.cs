namespace GimSirick
{
    partial class frmPlanes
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
            dgvPlanes = new DataGridView();
            label1 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtPrecio = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnVolver = new Button();
            numDuracion = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuracion).BeginInit();
            SuspendLayout();
            // 
            // dgvPlanes
            // 
            dgvPlanes.AllowUserToAddRows = false;
            dgvPlanes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlanes.BackgroundColor = SystemColors.ActiveCaptionText;
            dgvPlanes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlanes.GridColor = SystemColors.InactiveBorder;
            dgvPlanes.Location = new Point(12, 12);
            dgvPlanes.MultiSelect = false;
            dgvPlanes.Name = "dgvPlanes";
            dgvPlanes.ReadOnly = true;
            dgvPlanes.RowHeadersVisible = false;
            dgvPlanes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlanes.Size = new Size(480, 91);
            dgvPlanes.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 142);
            label1.Name = "label1";
            label1.Size = new Size(154, 25);
            label1.TabIndex = 1;
            label1.Text = "Nombre del Plan";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.InactiveCaptionText;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = SystemColors.Window;
            txtNombre.Location = new Point(12, 181);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(480, 23);
            txtNombre.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(12, 233);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 4;
            label3.Text = "Precio";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(261, 233);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 5;
            label4.Text = "Duración (dias)";
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = SystemColors.InactiveCaptionText;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.ForeColor = SystemColors.Window;
            txtPrecio.Location = new Point(12, 268);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(231, 23);
            txtPrecio.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Location = new Point(12, 339);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 24);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Location = new Point(112, 339);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 24);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Location = new Point(212, 339);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 24);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(389, 339);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 24);
            btnVolver.TabIndex = 13;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // numDuracion
            // 
            numDuracion.BackColor = SystemColors.InactiveCaptionText;
            numDuracion.ForeColor = SystemColors.Window;
            numDuracion.Location = new Point(261, 268);
            numDuracion.Name = "numDuracion";
            numDuracion.Size = new Size(222, 23);
            numDuracion.TabIndex = 14;
            // 
            // frmPlanes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(504, 421);
            Controls.Add(numDuracion);
            Controls.Add(btnVolver);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtPrecio);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(dgvPlanes);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "frmPlanes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fmrPlanes";
            ((System.ComponentModel.ISupportInitialize)dgvPlanes).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuracion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPlanes;
        private Label label1;
        private TextBox txtNombre;
        private Label label3;
        private Label label4;
        private TextBox txtPrecio;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnVolver;
        private NumericUpDown numDuracion;
    }
}