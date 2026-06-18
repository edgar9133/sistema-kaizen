using Dapper;
using Microsoft.Data.SqlClient;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioDepartamento
    {
        Task Actualizar(Departamento modelo);
        Task Crear(Departamento modelo);
        Task Eliminar(int id);
        Task<bool> ExisteDepartamentoPorId(int id);
        Task<Departamento?> ObtenerDepartamentoPorId(int id);
        Task<IEnumerable<Departamento>> ObtenerDepartamentos();
        Task<IEnumerable<Departamento>> ObtenerDepartamentosPorIdUsuario(string nomina);
        Task<IEnumerable<Departamento>> ObtenerDepartamentosTaller();
        Task<IEnumerable<Departamento>> ObtenerTodosDepartamentos();
    }

    public class RepositorioDepartamento: IRepositorioDepartamento
    {
        private readonly string connectionString;

        public RepositorioDepartamento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task<IEnumerable<Departamento>> ObtenerDepartamentosTaller()
        {
            using var connection = new SqlConnection(connectionString);
            string nombre = "TALLER KAIZEN";
            return await connection.QueryAsync<Departamento>(@"SELECT Id, Nombre, SubNombre, Nomenclatura FROM Departamento
                                                              WHERE Nombre = @Nombre AND Estatus = 'ACTIVO';", new {nombre});
        }

        public async Task<IEnumerable<Departamento>> ObtenerDepartamentos()
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<Departamento>(@"SELECT Id, Nombre, SubNombre, Nomenclatura FROM Departamento
                                                              WHERE Estatus = 'ACTIVO';");
        }

        public async Task<IEnumerable<Departamento>> ObtenerDepartamentosPorIdUsuario(string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<Departamento>(@"
                            SELECT Departamento.Id, Departamento.SubNombre 
                            FROM Departamento 
                            INNER JOIN Usuario_Departamento ON Usuario_Departamento.IdDepartamento = Departamento.Id 
                            WHERE Usuario_Departamento.IdUsuario = @IdUsuario;", new {IdUsuario = idUsuario});
        }


        public async Task<IEnumerable<Departamento>> ObtenerTodosDepartamentos()
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<Departamento>(@"SELECT * FROM Departamento;");
        }


        public async Task Eliminar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();


            await connection.ExecuteAsync(
                    @"DELETE Departamento WHERE Id=@Id;", new {Id=id});
        }

        public async Task Crear(Departamento modelo)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();


            await connection.ExecuteAsync(
                    @"INSERT INTO Departamento (Nombre, SubNombre, Estatus, FechaAlta, Nomenclatura) 
                    VALUES (@Nombre, @SubNombre, 'ACTIVO', GETDATE(), @Nomenclatura);",
                    modelo
                    );
        }

        public async Task Actualizar(Departamento modelo)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();

            if (modelo.Estatus == "INACTIVO")
            {
                modelo.FechaBaja = DateTime.Now;
                modelo.FechaAlta = null;
            }

            if (modelo.Estatus == "ACTIVO")
            {
                modelo.FechaAlta = DateTime.Now;
                modelo.FechaBaja = null;
            }

            await connection.ExecuteAsync(
                    @"UPDATE Departamento SET Nombre=@Nombre, SubNombre=@SubNombre, Estatus=@Estatus, FechaAlta=@FechaAlta, 
                    FechaBaja=@FechaBaja, Nomenclatura=@Nomenclatura WHERE Id=@Id
                    ;", modelo);
        }

        public async Task<bool> ExisteDepartamentoPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            var respuesta = await connection.QueryFirstOrDefaultAsync<bool>(
                @"SELECT Id FROM Usuario_Departamento WHERE IdDepartamento = @Id;",
                new { id });


            return respuesta;
        }

        public async Task<Departamento?> ObtenerDepartamentoPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Departamento>(
                @"SELECT * FROM Departamento WHERE Id = @Id;",
                new { id });

         }


    }
}
