using Dapper;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Transactions;
using TallerKaizen.Filtros;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioOrdenUsuario
    {
        Task<OrdenUsuarioView> BuscarPorId(int id, string nomina);
        Task<OrdenUsuarioViewPreview> BuscarPorIdPreview(int idOrden, string nomina);
        Task<int> Crear(OrdenUsuarioView ordenUsuario);
        Task<int> Eliminar(int idOrden);
        Task Actualizar(OrdenUsuarioView ordenUsuario);
        Task<IEnumerable<OrdenUsuarioView>> BuscarPorId(string nomina, FiltroOrden filtroOrden);
        Task<IEnumerable<OrdenUsuarioView>> BuscarTodo();
    }

    public class RepositorioOrdenUsuario: IRepositorioOrdenUsuario
    {
        private readonly string connectionString;
        private readonly IRepositorioArea repositorioArea;

        public RepositorioOrdenUsuario(IConfiguration configuration, IRepositorioArea repositorioArea)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            this.repositorioArea = repositorioArea;
        }

        public async Task<int> Crear(OrdenUsuarioView ordenUsuario)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();
            
            try
            {
                ordenUsuario.FechaAlta = DateTime.Now;
                ordenUsuario.IdDepartamento = await connection.QuerySingleAsync<int>(@"
                SELECT IdDepartamento FROM Usuario_Departamento WHERE IdUsuario = @IdUsuario AND IdDepartamento = @IdDepartamento ", ordenUsuario, transaction);


                var idOrden = await connection.QuerySingleAsync<int>(@"INSERT INTO OrdenUsuario 
                (FechaAlta, Motivo, IdTipoRequerimiento, FechaRequerida, Descripcion, IdUsuario, Titulo, Nomenclatura, 
                IdAreaTaller, IdDepartamento) VALUES
                (@FechaAlta, @Motivo, @IdTipoRequerimiento, @FechaRequerida, @Descripcion, @IdUsuario, @Titulo, @Nomenclatura, @IdAreaTaller,
                @IdDepartamento);
                SELECT CAST(SCOPE_IDENTITY() as int);", ordenUsuario, transaction);

                await connection.ExecuteAsync(
                @"INSERT INTO OrdenEstatus (IdOrden, EstatusNivel, FechaCambio, IdUsuario)
                VALUES (@IdOrden, @EstatusNivel, @FechaCambio, @IdUsuario);",
                new { IdOrden = idOrden, EstatusNivel = 1, FechaCambio = DateTime.Now, IdUsuario = ordenUsuario.IdUsuario }, transaction);
                foreach (var idarea in ordenUsuario.Areas)
                {
                    await connection.ExecuteAsync(
                    @"INSERT INTO Orden_Area (IdOrden, IdArea)
                                VALUES (@IdOrden, @IdArea);",
                    new { IdOrden = idOrden, IdArea = idarea }, transaction);

                }

                foreach(var imagen in ordenUsuario.Imagenes)              
                {
                    await connection.ExecuteAsync(
                     @"INSERT INTO Imagen (IdOrden, Imagen, Nombre, Tipo)
                     VALUES (@IdOrden, @Imagen, @Nombre, @Tipo);",
                     new { IdOrden = idOrden, Imagen=imagen.Datos, Nombre=imagen.Nombre, Tipo=imagen.Tipo}, transaction);
                }

                transaction.Commit();
                return idOrden;

            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al insertar en Orden" + ex.Message);
                Debug.WriteLine("Error al insertar en Orden" + ex.Message);
                transaction.Rollback();
                throw;
            }
        }

        public async Task Actualizar(OrdenUsuarioView ordenUsuario)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                ordenUsuario.IdDepartamento = await connection.QuerySingleAsync<int>(@"
                SELECT IdDepartamento FROM Usuario_Departamento WHERE IdUsuario = @IdUsuario AND IdDepartamento = @IdDepartamento", ordenUsuario, transaction);


                var id = await connection.ExecuteAsync(@"UPDATE OrdenUsuario SET 
                Motivo = @Motivo,
                IdTipoRequerimiento = @IdTipoRequerimiento,
                FechaRequerida = @FechaRequerida,
                Descripcion = @Descripcion,
                IdUsuario = @IdUsuario,
                Titulo = @Titulo,
                Nomenclatura = @Nomenclatura,
                IdAreaTaller = @IdAreaTaller,
                IdDepartamento = @IdDepartamento
                WHERE IdOrden = @IdOrden;", ordenUsuario, transaction);


                await connection.ExecuteAsync(
                @"DELETE FROM Orden_Area WHERE IdOrden = @IdOrden;",
                new { IdOrden = ordenUsuario.IdOrden }, transaction);



                foreach (var idarea in ordenUsuario.Areas)
                {
                    await connection.ExecuteAsync(
                    @"INSERT INTO Orden_Area (IdOrden, IdArea)
                                VALUES (@IdOrden, @IdArea);",
                    new { IdOrden = ordenUsuario.IdOrden, IdArea = idarea }, transaction);
                }


                if (ordenUsuario.Imagenes != null && ordenUsuario.Imagenes.Any())
                {
                    await connection.ExecuteAsync(
                    @"DELETE FROM Imagen WHERE IdOrden = @IdOrden;",
                    new { IdOrden = ordenUsuario.IdOrden }, transaction);

                    foreach (var imagen in ordenUsuario.Imagenes)
                    {
                        await connection.ExecuteAsync(
                         @"INSERT INTO Imagen (IdOrden, Imagen, Nombre, Tipo)
                     VALUES (@IdOrden, @Imagen, @Nombre, @Tipo);",
                         new { IdOrden = ordenUsuario.IdOrden, Imagen = imagen.Datos, Nombre = imagen.Nombre, Tipo = imagen.Tipo }, transaction);
                    }
                }

                transaction.Commit();

            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error al actualizar Orden: " + ex.Message);
                Debug.WriteLine("Error al actualizar OrdenE: " + ex.Message);
                transaction.Rollback();
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar Orden: " + ex.Message);
                Debug.WriteLine("Error al actualizar OrdenE: " + ex.Message);
                transaction.Rollback();
                throw;
            }
        }


        public async Task<IEnumerable<OrdenUsuarioView>> BuscarPorId(string idUsuario, FiltroOrden filtroOrden)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<OrdenUsuarioView>(@"
            SELECT 
            O.Codigo, 
            O.IdOrden, 
            O.Titulo, 
			ISNULL(R.Observaciones,'') AS Observaciones,
            O.FechaAlta, 
            O.FechaRequerida, 
            O.IdUsuario, 
            O.Descripcion, 
            EN.Nombre AS Estatus,
            STRING_AGG(A.Nivel3, ', ') AS Nivel3S,
			ISNULL(CAST(T.HorasTrabajadas AS DECIMAL(10,2))/NULLIF(R.HorasHombre, 0) * 100, 0) AS Porcentaje
            FROM OrdenUsuario O
            LEFT JOIN Orden_Area OA ON OA.IdOrden = O.IdOrden
            LEFT JOIN Area A ON A.Id = OA.IdArea
            LEFT JOIN OrdenEstatus OE ON OE.IdOrden = O.IdOrden
            LEFT JOIN EstatusNivel EN ON OE.EstatusNivel = EN.Nivel
			LEFT JOIN OrdenResponsable R ON R.IdOrden = O.IdOrden
			LEFT JOIN (SELECT IdOrden, SUM(DATEDIFF(SECOND, Inicio, Fin)) AS HorasTrabajadas FROM Trabajo GROUP BY IdOrden) T ON T.IdOrden = O.IdOrden
            WHERE O.IdUsuario = @IdUsuario 
              AND (@EstatusNivel IS NULL OR OE.EstatusNivel = @EstatusNivel)
            GROUP BY O.Codigo, O.IdOrden, O.Titulo, O.FechaAlta, O.FechaRequerida, O.IdUsuario, O.Descripcion, EN.Nombre, 
            R.Observaciones, R.HorasHombre, T.HorasTrabajadas ORDER BY O.IdOrden DESC", 
                            new {idUsuario, filtroOrden?.EstatusNivel});
        }


        public async Task<OrdenUsuarioView> BuscarPorId(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            var dto = await connection.QueryFirstOrDefaultAsync<OrdenUsuarioView>(@"SELECT OrdenUsuario.IdOrden, Codigo, Motivo, 
                            OrdenUsuario.FechaAlta, FechaRequerida, IdUsuario, Descripcion, IdAreaTaller,
                            TipoRequerimiento.Nombre AS TipoRequerimientoS, IdTipoRequerimiento, Titulo, IdDepartamento
                            FROM OrdenUsuario 
                            INNER JOIN TipoRequerimiento ON TipoRequerimiento.Id = OrdenUsuario.IdTipoRequerimiento
                            WHERE OrdenUsuario.IdOrden = @idOrden AND OrdenUsuario.IdUsuario = @IdUsuario;", new { idOrden, idUsuario });


            return dto;
        }

        public async Task<IEnumerable<OrdenUsuarioView>> BuscarTodo()
        {
            using var connection = new SqlConnection(connectionString);

            var modelo = await connection.QueryAsync<OrdenUsuarioView>(@"SELECT Codigo, OrdenUsuario.IdOrden, Titulo, Titulo, 
                            OrdenUsuario.FechaAlta AS FechaAlta, FechaRequerida,
                            Nivel3 AS Nivel3S, OrdenUsuario.IdUsuario, Descripcion, EstatusNivel.Nombre As Estatus
                            FROM OrdenUsuario
                            LEFT JOIN Orden_Area
                            ON Orden_Area.IdOrden = OrdenUsuario.IdOrden
							LEFT JOIN Area
							ON Area.Id = Orden_Area.IdArea
							LEFT JOIN OrdenEstatus
							ON OrdenEstatus.IdOrden = OrdenUsuario.IdOrden
							LEFT JOIN EstatusNivel 
							ON OrdenEstatus.EstatusNivel = EstatusNivel.Nivel;");

            return modelo;
        }

        public async Task<OrdenUsuarioViewPreview> BuscarPorIdPreview(int idOrden, string idUsuario)
        {
            using var connection = new SqlConnection(connectionString);

            var dto = await connection.QueryFirstOrDefaultAsync<OrdenUsuarioViewPreview>(@"
                            SELECT OrdenUsuario.IdUsuario, OrdenUsuario.IdOrden, Codigo, Motivo, 
                            OrdenUsuario.FechaAlta, CONVERT(varchar, FechaRequerida, 103) AS FechaRequerida, OrdenUsuario.IdUsuario, 
                            TGUsers.dbo.AspNetUsers.UserName, Descripcion, IdAreaTaller,
                            TipoRequerimiento.Nombre AS TipoRequerimientoS, IdTipoRequerimiento, Titulo, EstatusNivel
                            FROM OrdenUsuario 
                            INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = OrdenUsuario.IdUsuario
                            INNER JOIN TipoRequerimiento ON TipoRequerimiento.Id = OrdenUsuario.IdTipoRequerimiento
							INNER JOIN OrdenEstatus ON OrdenEstatus.IdOrden = OrdenUsuario.IdOrden
                            WHERE OrdenUsuario.IdOrden = @idOrden AND OrdenUsuario.IdUsuario = @IdUsuario                        
                            ;", new { idOrden, idUsuario });

            return dto;
        }

        public async Task<int> Eliminar(int idOrden)
        {
            using var connection = new SqlConnection(connectionString);

            int filasAfectadas = await connection.ExecuteAsync(@"DELETE FROM OrdenUsuario WHERE IdOrden = @IdOrden;", new { IdOrden = idOrden });

            return filasAfectadas;

        }


    }
}
