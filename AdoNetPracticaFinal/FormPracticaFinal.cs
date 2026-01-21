using AdoNetPracticaFinal.Models;
using AdoNetPracticaFinal.Repositories;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace AdoNetPracticaFinal
{
    public partial class FormPracticaFinal : Form
    {

        RepositoryDepartamentoEmpleados repo;
        public FormPracticaFinal()
        {
            InitializeComponent();
            this.repo = new RepositoryDepartamentoEmpleados();
            this.LoadDepartamentos();
        }
        private async Task LoadDepartamentos()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            this.cmbDepartamentos.Items.Clear();
            foreach (Departamento dept in departamentos)
            {
                this.cmbDepartamentos.Items.Add(dept.DNombre);
            }
        }

        private async void btnInsertar_Click(object sender, EventArgs e)
        {
            string nombre = this.txtNombre.Text;
            string localidad = this.txtLocalidad.Text;
            await this.repo.InsertDepartamentoAsync(nombre, localidad);
            this.cmbDepartamentos.Items.Clear();
            this.LoadDepartamentos();
            this.txtNombre.Clear();
            this.txtLocalidad.Clear();
            MessageBox.Show("Departamento insertado correctamente");
        }

        private async void cmbDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            string dnombre = this.cmbDepartamentos.SelectedItem.ToString();

            Departamento departamento = departamentos.Where(x => x.DNombre == dnombre).FirstOrDefault();
            this.txtId.Text = departamento.DeptNo.ToString();
            this.txtNombre.Text = departamento.DNombre.ToString();
            this.txtLocalidad.Text = departamento.Localizacion.ToString();


            List<Empleado> empleados = await this.repo.GetEmpleadosDepartamentoAsync(departamento.DNombre);
            this.lstEmpleados.Items.Clear();
            foreach (Empleado empleado in empleados)
            {
                string linea = empleado.Apellido + " - " + empleado.Oficio + " - " + empleado.Salario + "€";
                this.lstEmpleados.Items.Add(linea);
            }

        }

        private async void lstEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            string empSeleccionado = this.lstEmpleados.SelectedItem.ToString();
            string[] trozos = empSeleccionado.Split(" - ");
            Empleado empleado = await this.repo.GetDatosEmpleadoAsync(trozos[0]);

            this.txtApellido.Text = empleado.Apellido;
            this.txtOficio.Text = empleado.Oficio;
            this.txtSalario.Text = empleado.Salario;


        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            string apellido = this.txtApellido.Text;
            string oficio = this.txtOficio.Text;
            string salario = this.txtSalario.Text;
            await this.repo.UpdateEmpleadoAsync(apellido,oficio,salario);
            this.lstEmpleados.Items.Clear();
            this.LoadEmpleadosAsync();
            this.txtApellido.Clear();
            this.txtOficio.Clear();
            this.txtSalario.Clear();
            MessageBox.Show("Empleado actualizado correctamente");
        }

        private async Task LoadEmpleadosAsync()
        {
            this.lstEmpleados.Items.Clear();
            string dnombre = this.cmbDepartamentos.SelectedItem.ToString();
            List<Empleado> empleados = await this.repo.GetEmpleadosDepartamentoAsync(dnombre);
            this.lstEmpleados.Items.Clear();
            foreach (Empleado empleado in empleados)
            {
                string linea = empleado.Apellido + " - " + empleado.Oficio + " - " + empleado.Salario + "€";
                this.lstEmpleados.Items.Add(linea);
            }
        }
    }
}
