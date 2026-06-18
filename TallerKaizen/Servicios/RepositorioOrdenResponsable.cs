using Dapper;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Net.NetworkInformation;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioOrdenResponsable
    {
        Task<OrdenResponsable> ConsultarPorId(int idOrden);
        Task<bool> Existe(int idOrden);
        Task Guardar(OrdenResponsable orden, string nomina);
        Task Actualizar(OrdenResponsable orden);
        Task AtenderOrden(int idOrden, string nomina);
        Task<int> ExisteOrdenIniciada(int idOrden, string nomina);
        Task ActualizarFechaEstimada(int idOrden, DateTime fecha);
        Task ActualizarFechaReal(int idOrden);
        Task<int> ExisteOrdenIniciadaGeneral(int idOrden);
    }
    public class RepositorioOrdenResponsable : IRepositorioOrdenResponsable
    {
        private readonly string connectionString;

        public RepositorioOrdenResponsable(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task<bool> Existe(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT COUNT(*) FROM OrdenResponsable WHERE IdOrden = @IdOrden";

            int count = await connection.QueryFirstOrDefaultAsync<int>(sql, new { IdOrden = idOrden });

            return count > 0;
        }

        public async Task AtenderOrden(int idOrden, string idUsuario)
        {
            var id = await ExisteOrdenIniciada(idOrden, idUsuario);
            if (id > 0)
            {
                await GuardarFinOrden(idOrden, id);
            }
            else
            {
                await GuardarInicioOrden(idOrden, idUsuario);
            }
        }

        public async Task<int> ExisteOrdenIniciada(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT Id FROM Trabajo 
            WHERE IdOrden = @IdOrden AND IdUsuario = @IdUsuario AND Fin IS NULL";

            int id = await connection.QueryFirstOrDefaultAsync<int>(sql, new { IdOrden = idOrden, IdUsuario = idUsuario });

            return id;
        }

        public async Task<int> ExisteOrdenIniciadaGeneral(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT Id FROM Trabajo 
            WHERE IdOrden = @IdOrden AND Fin IS NULL";

            int id = await connection.QueryFirstOrDefaultAsync<int>(sql, new { IdOrden = idOrden });

            return id;
        }


        public async Task GuardarInicioOrden(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
            INSERT INTO Trabajo (IdOrden, IdUsuario, Inicio) VALUES (@IdOrden, @IdUsuario, @Inicio)
        ";

            await connection.ExecuteAsync(sql, new { idOrden = idOrden, IdUsuario = idUsuario, Inicio=DateTime.Now });
        }

        public async Task GuardarFinOrden(int idOrden, int id)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
            UPDATE Trabajo SET Fin = @Fin WHERE Id=@id
        ";

            await connection.ExecuteAsync(sql, new { Id = id, Fin = DateTime.Now });
        }




        public async Task Guardar(OrdenResponsable orden, string IdUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try { 

                 var sql = @"
                 INSERT INTO OrdenResponsable
                 (IdOrden, Seguridad, Calidad, Entrega, Costo, EntregaMaterial, 
                 CostoFabricacion, CostoProveedor, HorasHombre, Observaciones, 
                 FechaAlta)
                 VALUES
                 (@IdOrden, @Seguridad, @Calidad, @Entrega, @Costo, @EntregaMaterial, 
                 @CostoFabricacion, @CostoProveedor, @HorasHombre, @Observaciones, 
                 CONVERT(VARCHAR, GETDATE(), 120));
                  ";

                 await connection.ExecuteAsync(sql, orden, transaction);

                 await connection.ExecuteAsync(
                 @"UPDATE OrdenEstatus SET EstatusNivel = @EstatusNivel, FechaCambio = @FechaCambio, IdUsuario = @IdUsuario
                 WHERE IdOrden = @IdOrden;",
                 new { IdOrden = orden.IdOrden, EstatusNivel = 2, FechaCambio = DateTime.Now, IdUsuario = IdUsuario }, transaction);
                 transaction.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al insertar en Orden" + ex.Message);
                Debug.WriteLine("Error al insertar en Orden" + ex.Message);
                transaction.Rollback();
                throw;
            }
        }

        public async Task Actualizar(OrdenResponsable orden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
            UPDATE OrdenResponsable
            SET 
                Seguridad = @Seguridad,
                Calidad = @Calidad,
                Entrega = @Entrega,
                Costo = @Costo,
                EntregaMaterial = @EntregaMaterial,
                CostoFabricacion = @CostoFabricacion,
                CostoProveedor = @CostoProveedor,
                HorasHombre = @HorasHombre,
                Observaciones = @Observaciones
            WHERE IdOrden = @IdOrden;
        ";

            await connection.ExecuteAsync(sql, orden);
        }



        public async Task<OrdenResponsable> ConsultarPorId(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);
            
            var orden = await connection.QueryFirstOrDefaultAsync<OrdenResponsable>(@"SELECT OrdenResponsable.IdOrden, Seguridad, Calidad, 
                            Entrega, Costo, EntregaMaterial, CostoFabricacion, CostoProveedor,
                            HorasHombre, Observaciones, EstatusNivel, FechaEstimaEntrega
                            FROM OrdenResponsable      
                            LEFT JOIN OrdenEstatus ON OrdenEstatus.IdOrden = OrdenResponsable.IdOrden
                            WHERE OrdenResponsable.IdOrden = @idOrden;", new { idOrden });
            

            return orden;

        }

        public async Task ActualizarFechaEstimada(int idOrden, DateTime fecha)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
            UPDATE OrdenResponsable
            SET 
            FechaEstimaEntrega = @Fecha
            WHERE IdOrden = @IdOrden;";

            await connection.ExecuteAsync(sql, new {IdOrden=idOrden, Fecha=fecha});
        }

        public async Task ActualizarFechaReal(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
            UPDATE OrdenResponsable
            SET 
            FechaRealEntrega = GETDATE()
            WHERE IdOrden = @IdOrden;";

            await connection.ExecuteAsync(sql, new { IdOrden = idOrden });
        }
    }
}