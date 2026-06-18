using Dapper;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioConfiguracion
    {
        Task Actualizar(Configuracion configuracion);
        Task<Configuracion> BuscarConfiguracion();
        Task Crear(Configuracion configuracion);
    }

    public class RepositorioConfiguracion : IRepositorioConfiguracion
    {
        private readonly string connectionString = "";

        public RepositorioConfiguracion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        public async Task<Configuracion> BuscarConfiguracion()
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Configuracion>(
                @"SELECT id, cc, puerto FROM Configuracion"
            );
        }

        public async Task Crear(Configuracion configuracion)
        {
            using var connection = new SqlConnection(connectionString);
            configuracion.Id = 1;
            await connection.ExecuteAsync(
                @"INSERT INTO Configuracion (id, cc, puerto) VALUES (@id, @cc, @puerto);"
                , configuracion);

        }

        public async Task Actualizar(Configuracion configuracion)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.ExecuteAsync(@"
            UPDATE Configuracion SET cc=@cc, puerto=@puerto WHERE id=@id
            ;", configuracion);
        }

    }
}
