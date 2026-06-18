using Dapper;
using Microsoft.Data.SqlClient;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioTipoRequerimiento
    {
        Task Actualizar(TipoRequerimiento modelo, string nomina);
        Task<IEnumerable<TipoRequerimiento>> BuscarRequerimientos();
        Task Crear(TipoRequerimiento modelo, string nomina);
        Task Eliminar(int id, string nomina);
        Task<bool> ExisteTipoRequerimientoPorId(int id);
    }

    public class RepositorioTipoRequerimiento : IRepositorioTipoRequerimiento
    {
        private readonly string connectionString;

        public RepositorioTipoRequerimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<TipoRequerimiento>> BuscarRequerimientos()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<TipoRequerimiento>("SELECT Id, Nombre FROM TipoRequerimiento;");
        }

        public async Task Crear(TipoRequerimiento modelo, string nomina)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();


            await connection.ExecuteAsync(
                    @"INSERT INTO TipoRequerimiento (Nombre) 
                    VALUES (@Nombre);",
                    modelo
                    );
        }

        public async Task Actualizar(TipoRequerimiento modelo, string nomina)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();


            await connection.ExecuteAsync(
                    @"UPDATE TipoRequerimiento SET Nombre=@Nombre WHERE Id=@Id
                    ;", modelo);
        }

        public async Task<bool> ExisteTipoRequerimientoPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            var respuesta = await connection.QueryFirstOrDefaultAsync<bool>(
                @"SELECT Id FROM TipoRequerimiento WHERE Id = @Id;",
                new { id });


            return respuesta;
        }

        public async Task Eliminar(int id, string nomina)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await connection.ExecuteAsync(
                    @"DELETE TipoRequerimiento WHERE Id=@Id;", new { Id=id });
        }


    }
}
