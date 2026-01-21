namespace AdoNetPracticaFinal
{
    partial class FormPracticaFinal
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
            label1 = new Label();
            label2 = new Label();
            cmbDepartamentos = new ComboBox();
            txtId = new TextBox();
            txtNombre = new TextBox();
            label3 = new Label();
            txtLocalidad = new TextBox();
            label4 = new Label();
            txtSalario = new TextBox();
            Salario = new Label();
            txtOficio = new TextBox();
            label6 = new Label();
            txtApellido = new TextBox();
            label7 = new Label();
            label8 = new Label();
            lstEmpleados = new ListBox();
            btnInsertar = new Button();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(146, 25);
            label1.TabIndex = 0;
            label1.Text = "Departamentos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 94);
            label2.Name = "label2";
            label2.Size = new Size(29, 25);
            label2.TabIndex = 1;
            label2.Text = "Id";
            // 
            // cmbDepartamentos
            // 
            cmbDepartamentos.FormattingEnabled = true;
            cmbDepartamentos.Location = new Point(12, 47);
            cmbDepartamentos.Name = "cmbDepartamentos";
            cmbDepartamentos.Size = new Size(192, 23);
            cmbDepartamentos.TabIndex = 2;
            cmbDepartamentos.SelectedIndexChanged += cmbDepartamentos_SelectedIndexChanged;
            // 
            // txtId
            // 
            txtId.Location = new Point(12, 122);
            txtId.Name = "txtId";
            txtId.Size = new Size(192, 23);
            txtId.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 192);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(192, 23);
            txtNombre.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 164);
            label3.Name = "label3";
            label3.Size = new Size(83, 25);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            // 
            // txtLocalidad
            // 
            txtLocalidad.Location = new Point(12, 258);
            txtLocalidad.Name = "txtLocalidad";
            txtLocalidad.Size = new Size(192, 23);
            txtLocalidad.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 230);
            label4.Name = "label4";
            label4.Size = new Size(93, 25);
            label4.TabIndex = 6;
            label4.Text = "Localidad";
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(596, 192);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(192, 23);
            txtSalario.TabIndex = 13;
            // 
            // Salario
            // 
            Salario.AutoSize = true;
            Salario.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Salario.Location = new Point(596, 164);
            Salario.Name = "Salario";
            Salario.Size = new Size(70, 25);
            Salario.TabIndex = 12;
            Salario.Text = "Salario";
            // 
            // txtOficio
            // 
            txtOficio.Location = new Point(596, 126);
            txtOficio.Name = "txtOficio";
            txtOficio.Size = new Size(192, 23);
            txtOficio.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(596, 98);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 10;
            label6.Text = "Oficio";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(596, 56);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(192, 23);
            txtApellido.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(596, 28);
            label7.Name = "label7";
            label7.Size = new Size(83, 25);
            label7.TabIndex = 8;
            label7.Text = "Apellido";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(250, 9);
            label8.Name = "label8";
            label8.Size = new Size(105, 25);
            label8.TabIndex = 14;
            label8.Text = "Empleados";
            // 
            // lstEmpleados
            // 
            lstEmpleados.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstEmpleados.FormattingEnabled = true;
            lstEmpleados.Location = new Point(250, 47);
            lstEmpleados.Name = "lstEmpleados";
            lstEmpleados.Size = new Size(309, 298);
            lstEmpleados.TabIndex = 15;
            lstEmpleados.SelectedIndexChanged += lstEmpleados_SelectedIndexChanged;
            // 
            // btnInsertar
            // 
            btnInsertar.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertar.Location = new Point(12, 292);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(192, 59);
            btnInsertar.TabIndex = 16;
            btnInsertar.Text = "Insertar Departamento";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(596, 236);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(192, 59);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // FormPracticaFinal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 371);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsertar);
            Controls.Add(lstEmpleados);
            Controls.Add(label8);
            Controls.Add(txtSalario);
            Controls.Add(Salario);
            Controls.Add(txtOficio);
            Controls.Add(label6);
            Controls.Add(txtApellido);
            Controls.Add(label7);
            Controls.Add(txtLocalidad);
            Controls.Add(label4);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(txtId);
            Controls.Add(cmbDepartamentos);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormPracticaFinal";
            Text = "FormPracticaFinal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbDepartamentos;
        private TextBox txtId;
        private TextBox txtNombre;
        private Label label3;
        private TextBox txtLocalidad;
        private Label label4;
        private TextBox txtSalario;
        private Label Salario;
        private TextBox txtOficio;
        private Label label6;
        private TextBox txtApellido;
        private Label label7;
        private Label label8;
        private ListBox lstEmpleados;
        private Button btnInsertar;
        private Button btnUpdate;
    }
}