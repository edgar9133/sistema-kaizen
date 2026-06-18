using Dapper;
using Microsoft.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Reflection;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioOrdenEstatus
    {
        Task CambiarEstatus(int idOrden, string Nomina, int nivel);
        Task<int> ObtenerEstatus(int idOrden);
    }

    public class RepositorioOrdenEstatus: IRepositorioOrdenEstatus
    {
        private readonly string connectionString;

        public RepositorioOrdenEstatus(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task CambiarEstatus(int idOrden, string IdUsuario, int nivel)
        {

            using var connection = new SqlConnection(connectionString);


            await connection.ExecuteAsync(
                    @"UPDATE OrdenEstatus SET EstatusNivel=@Nivel, FechaCambio=@FechaCambio, IdUsuario=@IdUsuario WHERE IdOrden=@IdOrden;
                    ;", new { Nivel=nivel, IdOrden=idOrden, FechaCambio=DateTime.Now, IdUsuario = IdUsuario });
        }

        public async Task<int> ObtenerEstatus(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT EstatusNivel FROM OrdenEstatus WHERE IdOrden = @IdOrden";
            int nivel = await connection.QueryFirstOrDefaultAsync<int>(sql, new { IdOrden = idOrden });

            return nivel;

        }



    }
}
