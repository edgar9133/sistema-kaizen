using Dapper;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioArea
    {
        Task<IEnumerable<Area>> BuscarNivel1();
        Task<IEnumerable<Area>> BuscarNivel2(string nivel1);
        Task<IEnumerable<Area>> BuscarNivel3(string nivel2);
        Task Crear_Orden_Area(int idOrden, int idArea, string nomina);
        Task<IEnumerable<Area>> ObtenerAreasPorOrden(int idOrden, string nomina);
        Task<IEnumerable<Area>> ObtenerAreas();
        Task<Area?> ObtenerAreaPorId(int id);
        Task Actualizar(Area modelo, string nomina);
        Task Eliminar(int id, string nomina);
        Task<bool> ExisteOrdenAreaPorId(int id);
        Task Crear(Area modelo, string nomina);
    }

    public class RepositorioArea : IRepositorioArea
    {
        private readonly string connectionString;

        public RepositorioArea(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        public async Task<IEnumerable<Area>> ObtenerAreasPorOrden(int idOrden, string IdUsuario)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Area>(@"
            SELECT Area.Id AS Id, Area.Nivel3 FROM OrdenUsuario
            INNER JOIN Orden_Area ON Orden_Area.IdOrden= OrdenUsuario.IdOrden
            INNER JOIN Area ON Area.Id = Orden_Area.IdArea
            WHERE Orden_Area.IdOrden = @idOrden AND IdUsuario = @IdUsuario
             
            ;", new {idOrden, IdUsuario});

        }

        public async Task<Area?> ObtenerAreaPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Area>(
                @"SELECT * FROM Area
                WHERE Id = @id;",
                new { id });
        }

        public async Task<IEnumerable<Area>> ObtenerAreas()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Area>(@"SELECT * FROM Area"
         );

        }


        public async Task<IEnumerable<Area>> BuscarNivel1()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Area>("SELECT Nivel1 FROM Area WHERE Estatus='ACTIVO' GROUP BY Nivel1;");

        }

        public async Task<IEnumerable<Area>> BuscarNivel2(string nivel1)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Area>("SELECT Id, Nivel1, Nivel2, Nivel3 FROM Area " +
                "WHERE Nivel1 = @nivel1 AND Estatus='ACTIVO';", new { nivel1});

        }

        public async Task<IEnumerable<Area>> BuscarNivel3(string nivel2)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Area>("SELECT Id, Nivel1, Nivel2, Nivel3 FROM Area WHERE Nivel2 = @nivel2;", new { nivel2 });

        }

        public async Task Crear_Orden_Area(int idOrden, int idArea, string nomina)
        {
            using var connection = new SqlConnection(connectionString);


            await connection.ExecuteAsync(
                    @"INSERT INTO Orden_Area (IdOrden, IdArea)
                    VALUES (@IdOrden, @IdArea);",
                    new { idOrden,  idArea });
        }

        public async Task Actualizar(Area modelo, string idUsuario)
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
                    @"UPDATE Area SET Nivel1=@Nivel1, Nivel2=@Nivel2, Nivel3=@Nivel3, Estatus=@Estatus, 
                    FechaAlta=@FechaAlta, FechaBaja=@FechaBaja WHERE Id=@Id
                    ;", modelo);
        }

        public async Task Eliminar(int id, string nomina)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await connection.ExecuteAsync(
                    @"DELETE Area WHERE Id=@Id;", new { id, Usuario = nomina });
        }


        public async Task<bool> ExisteOrdenAreaPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<bool>(
                @"SELECT id FROM Orden_Area
                WHERE IdArea = @id;",
                new { id });
        }

        public async Task Crear(Area modelo, string nomina)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();


            await connection.ExecuteAsync(
                    @"INSERT INTO Area (Nivel1, Nivel2, Nivel3, Estatus, FechaAlta) 
                    VALUES (@Nivel1, @Nivel2, @Nivel3, 'ACTIVO', GETDATE());",
                    modelo);
        }

    }
}
