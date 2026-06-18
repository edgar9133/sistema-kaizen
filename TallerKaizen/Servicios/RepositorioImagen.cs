using Dapper;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioImagen
    {
        Task<IEnumerable<Imagen>> BuscarPorOrden(int idOrden, string idUsuario);
    }



    public class RepositorioImagen : IRepositorioImagen
    {
        private readonly string connectionString;

        public RepositorioImagen(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Imagen>> BuscarPorOrden(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Imagen>(@"SELECT Imagen AS Datos, Nombre, Tipo FROM Imagen
                                                    INNER JOIN OrdenUsuario ON OrdenUsuario.IdOrden = Imagen.IdOrden
                                                    WHERE Imagen.IdOrden = @idOrden AND IdUsuario = @IdUsuario;", new { idOrden, idUsuario });
        }

    }
}
