using Dapper;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Diagnostics;
using System.Transactions;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{
    public interface IRepositorioOrdenAsignar
    {
        Task Actualizar(int idOrden, string nomina);
        Task Crear(int idOrden, string nomina);
        Task Eliminar(int idOrden, string nomina);
        Task<bool> EstaAsignada(int idOrden);
        Task<bool> Existe(int idOrden, string nomina);
    }

    public class RepositorioOrdenAsignar : IRepositorioOrdenAsignar
    {
        private readonly string connectionString;

        public RepositorioOrdenAsignar(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> Existe(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT COUNT(*) FROM OrdenResponsable 
                      LEFT JOIN OrdenAsignacion ON OrdenAsignacion.IdOrden = OrdenResponsable.IdOrden
                      WHERE OrdenResponsable.IdOrden = @IdOrden AND IdUsuario = @idUsuario";

            int count = await connection.QueryFirstOrDefaultAsync<int>(sql, new { idOrden, idUsuario });

            return count > 0;
        }

        public async Task<bool> EstaAsignada(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"SELECT COUNT(*) FROM OrdenResponsable 
                      INNER JOIN OrdenAsignacion ON OrdenAsignacion.IdOrden = OrdenResponsable.IdOrden
                      WHERE OrdenResponsable.IdOrden = @IdOrden";


            int count = await connection.QueryFirstOrDefaultAsync<int>(sql, new { idOrden });

            return count > 0;
        }

        public async Task Crear(int idOrden, string idUsuario)
        {

            bool estaAsignada = await EstaAsignada(idOrden);

            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();
            try
                {
                await connection.ExecuteAsync(@"INSERT INTO OrdenAsignacion (IdUsuario, IdOrden, Fecha)
                VALUES (@IdUsuario, @IdOrden, @Fecha )
                 ", new { IdUsuario = idUsuario, IdOrden = idOrden, Fecha = DateTime.Now }, transaction);

                if (!estaAsignada)
                {
                    await connection.ExecuteAsync(@"UPDATE OrdenEstatus SET EstatusNivel = @EstatusNivel, FechaCambio = @FechaCambio, IdUsuario=@IdUsuario
                                                WHERE IdOrden = @IdOrden",
                      new { EstatusNivel = 4, FechaCambio = DateTime.Now, IdUsuario = idUsuario, IdOrden = idOrden }, transaction);
                }



                int cantidad = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT Count(Id)
                FROM OrdenAsignacion WHERE IdOrden=@IdOrden;
                    ", new { idOrden }, transaction);

                if (cantidad > 1)
                {

                    double horas = await connection.QueryFirstOrDefaultAsync<double>(@"SELECT HorasHombre
                     FROM OrdenResponsable WHERE IdOrden=@IdOrden;
                    ", new { idOrden }, transaction);

                    double horasHombre = horas / cantidad;

                    await connection.ExecuteAsync(@"UPDATE OrdenResponsable SET HorasHombre=@HorasHombre WHERE IdOrden=@IdOrden"
                    , new { HorasHombre = horasHombre, IdOrden = idOrden }, transaction);
                }

                transaction.Commit();
            }
            catch (SqlException ex)
            {

                transaction.Rollback();
                throw;
            }

        }

        public async Task Actualizar(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {

                await connection.ExecuteAsync(@"UPDATE OrdenAsignacion SET Fecha=GETDATE() WHERE IdUsuario=@IdUsuario AND IdOrden=@IdOrden;           
            ", new { IdUsuario = idUsuario, IdOrden = idOrden, Fecha = DateTime.Now }, transaction);



            }
            catch (SqlException ex)
            {

                transaction.Rollback();
                throw;
            }

        }

        
        public async Task Eliminar(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {

                int cantidad = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT Count(Id)
                FROM OrdenAsignacion WHERE IdOrden=@IdOrden;
                    ", new { idOrden }, transaction);

                if (cantidad > 1)
                {

                    double horas = await connection.QueryFirstOrDefaultAsync<double>(@"SELECT HorasHombre
                     FROM OrdenResponsable WHERE IdOrden=@IdOrden;
                    ", new { idOrden }, transaction);

                    double horasHombre = horas * cantidad;

                    await connection.ExecuteAsync(@"UPDATE OrdenResponsable SET HorasHombre=@HorasHombre WHERE IdOrden=@IdOrden"
                    , new { HorasHombre = horasHombre, IdOrden = idOrden }, transaction);
                }
                else
                {
                    await connection.ExecuteAsync(@"UPDATE OrdenEstatus SET EstatusNivel=6 WHERE IdOrden=@IdOrden;           
                     ", new { idOrden }, transaction);
                }


               await connection.ExecuteAsync(@"DELETE FROM OrdenAsignacion WHERE IdUsuario=@IdUsuario AND IdOrden=@IdOrden;           
            ", new { IdUsuario = idUsuario, IdOrden = idOrden }, transaction);

                transaction.Commit();

            }
            catch (SqlException ex)
            {

                transaction.Rollback();
                throw;
            }


        }
    }
}
