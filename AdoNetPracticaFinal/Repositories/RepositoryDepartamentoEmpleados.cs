using AdoNetPracticaFinal.Helpers;
using AdoNetPracticaFinal.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

#region STORED PROCEDURE
/*
create procedure SP_TODOS_LOS_DEPARTAMENTOS
as
	select * FROM DEPT
go

create procedure SP_INSERTAR_DEPT
(@nombre nvarchar(50) , @localidad nvarchar(50))
as
	declare @id int
	select @id = MAX(DEPT_NO) + 10 from DEPT
	insert into DEPT values (@id,@nombre,@localidad)
go

create procedure SP_EMPLEADOS_DEPARTAMENTO
(@nombre NVARCHAR(50))
as
	declare @iddept int
	select @iddept = DEPT_NO from DEPT
	where DNOMBRE =@nombre

	select * from EMP where DEPT_NO=@iddept
go

alter procedure SP_EMPLEADO_DATOS
(@apellido NVARCHAR(50))
as
	select * from EMP where APELLIDO=@apellido
go

exec SP_EMPLEADO_DATOS 'SANCHA'

create procedure SP_EMPLEADO_ACTULIZAR(@apellido NVARCHAR(50),@oficio NVARCHAR(50),@salario NVARCHAR(50))
as
	update EMP set OFICIO = @oficio,SALARIO = @salario,APELLIDO = @apellido
		where APELLIDO = @apellido

go

select * from EMP
 */
#endregion

namespace AdoNetPracticaFinal.Repositories
{
    public class RepositoryDepartamentoEmpleados
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryDepartamentoEmpleados()
        {
            IConfigurationRoot configuration = HelperConfiguration.GetConfiguration();
            string connectionString = configuration.GetConnectionString("SqlLocalTajamar");
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "SP_TODOS_LOS_DEPARTAMENTOS";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> departamentos = new List<Departamento>();
            while (await this.reader.ReadAsync())
            {
                Departamento departamento = new Departamento();
                int id = int.Parse(this.reader["DEPT_NO"].ToString());
                string nombre = this.reader["DNOMBRE"].ToString();
                string localidad = this.reader["LOC"].ToString();
                departamento.DeptNo = (id);
                departamento.DNombre = (nombre);
                departamento.Localizacion = (localidad);

                departamentos.Add(departamento);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }
        public async Task InsertDepartamentoAsync(string nombre , string localidad)
        {
            string sql = "SP_INSERTAR_DEPT";
            SqlParameter pamNom = new SqlParameter("@nombre", nombre);
            SqlParameter pamLoc = new SqlParameter("@localidad", localidad);
            this.com.Parameters.Add(pamNom);
            this.com.Parameters.Add(pamLoc);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
        public async Task<List<Empleado>> GetEmpleadosDepartamentoAsync(string nombreDept)
        {
            string sql = "SP_EMPLEADOS_DEPARTAMENTO";
            SqlParameter pamNombre = new SqlParameter();
            pamNombre.ParameterName = "@nombre";
            pamNombre.Value = nombreDept;
            this.com.Parameters.Add(pamNombre);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Empleado> empleados = new List<Empleado>();
            while (await this.reader.ReadAsync())
            {
                Empleado empleado = new Empleado();
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                empleado.Apellido = (apellido);
                empleado.Oficio = (oficio);
                empleado.Salario = (salario);

                empleados.Add(empleado);

            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return empleados;
        }

        public async Task<Empleado> GetDatosEmpleadoAsync(string apellidoEmp)
        {
            string sql = "SP_EMPLEADO_DATOS";
            SqlParameter pamApellido = new SqlParameter();
            pamApellido.ParameterName = "@apellido";
            pamApellido.Value = apellidoEmp;
            this.com.Parameters.Add(pamApellido);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Empleado empleado = new Empleado();
            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                empleado.Apellido = (apellido);
                empleado.Oficio = (oficio);
                empleado.Salario = (salario);

            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return empleado;
        }

        public async Task UpdateEmpleadoAsync(string apellido , string oficio , string salario)
        {
            string sql = "SP_EMPLEADO_ACTULIZAR";
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.Parameters.AddWithValue("@salario", salario);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear ();
        }
    }
}
