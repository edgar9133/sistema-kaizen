using Dapper;
using Microsoft.Data.SqlClient;
using System.ClientModel.Primitives;
using TallerKaizen.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioPlan
    {
        Task Guardar(PlaneacionView modelo);
        Task<IEnumerable<EmpleadoHoras>> ObtenerPlan(DateTime semanai, DateTime semanaf);
        Task<IEnumerable<ResumenView>> Resumen(DateTime fechai, DateTime fechaf);
        Task<IEnumerable<ResumenView2>> Resumen2(DateTime fechai, DateTime fechaf);
    }


    public class RepositorioPlan : IRepositorioPlan
    {
        private readonly string connectionString;

        public RepositorioPlan(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }
        public async Task<IEnumerable<EmpleadoHoras>> ObtenerPlan(DateTime semanai, DateTime semanaf)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<EmpleadoHoras>(@"
             SELECT TGUsers.dbo.AspNetUsers.Id, TGUsers.dbo.AspNetUsers.UserName, Fecha, Horas From TGUsers.dbo.AspNetUsers
            LEFT JOIN Planeacion ON Planeacion.IdUsuario = TGUsers.dbo.AspNetUsers.Id
            AND Fecha BETWEEN @semanai AND @semanaf
            INNER JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id
            INNER JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetRoles.Id = TGUsers.dbo.AspNetUserRoles.RoleId
            WHERE TGUsers.dbo.AspNetRoles.NormalizedName = 'FV-STAFF-TALLER'            
            ;", new {semanai, semanaf});
        }

        public async Task Guardar(PlaneacionView modelo)
        {
            using var connection = new SqlConnection(connectionString);
            foreach(var empleado in modelo.Empleados)
            {
                var r = await Existe(empleado.IdUser, empleado.HorasDias[0].Fecha);
                if(r > 0)
                {
                    foreach (var item in empleado.HorasDias)
                    {
                        await connection.ExecuteAsync(
                            @"UPDATE Planeacion SET Horas = @Horas 
                             WHERE IdUsuario = @IdUser AND Fecha = @Fecha;"
                            , new { empleado.IdUser, item.Fecha, item.Horas });
                    }
                }
                else
                {
                    foreach (var item in empleado.HorasDias)
                    {
                        await connection.ExecuteAsync(
                            @"INSERT INTO Planeacion (IdUsuario, Fecha, Horas) VALUES (@IdUser, @Fecha, @Horas);"
                            , new { empleado.IdUser, item.Fecha, item.Horas });
                    }
                }

            }
        }

        public async Task<int> Existe(string idUser, DateTime fecha)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QuerySingleOrDefaultAsync<int>(
                    "SELECT COUNT(1) FROM Planeacion WHERE IdUsuario = @IdUser AND Fecha = @Fecha", new { idUser, fecha });
        }

        public async Task<IEnumerable<ResumenView>> Resumen(DateTime fechai, DateTime fechaf)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<ResumenView>(@"
            SELECT 
            u.UserName, ISNULL(orh.HorasOrdenes, 0) AS HorasOrdenes, 
            ISNULL(p.HorasPlaneacion, 0) AS HorasPlaneacion
            FROM TGUsers.dbo.AspNetUsers u
            LEFT JOIN (
	            SELECT oa.IdUsuario, SUM(orh.HorasHombre) AS HorasOrdenes
	            FROM OrdenAsignacion oa
	            INNER JOIN OrdenResponsable orh
	            ON orh.IdOrden = oa.IdOrden
	            INNER JOIN OrdenEstatus oe
	            ON oe.IdOrden = orh.IdOrden
	            WHERE oe.EstatusNivel IN (4,5,6)	
	            GROUP BY oa.IdUsuario
            ) orh ON orh.IdUsuario = u.Id
            LEFT JOIN (
	            SELECT IdUsuario, SUM(Horas) AS HorasPlaneacion
	            FROM Planeacion
	            WHERE Fecha BETWEEN @Fechai AND @Fechaf
	            GROUP BY IdUsuario	
            ) p ON p.IdUsuario = u.Id
            INNER JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = u.Id
            INNER JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetUserRoles.RoleId = TGUsers.dbo.AspNetRoles.Id
            WHERE TGUsers.dbo.AspNetRoles.NormalizedName = 'FV-STAFF-TALLER' ;", new {Fechai=fechai, Fechaf=fechaf});

        }


        public async Task<IEnumerable<ResumenView2>> Resumen2(DateTime fechai, DateTime fechaf)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<ResumenView2>(@"
            SELECT TGUsers.dbo.AspNetUsers.UserName, HorasTrabajadas, COUNT(A.IdOrden) AS CantidadOrdenes
            FROM TGUsers.dbo.AspNetUsers
            LEFT JOIN 
                (SELECT Trabajo.IdUsuario, CAST(SUM(DATEDIFF(SECOND, Inicio, Fin))/3600.0 AS DECIMAL(10,1)) HorasTrabajadas
                 FROM Trabajo INNER JOIN OrdenEstatus ON OrdenEstatus.IdOrden=Trabajo.IdOrden
            	 WHERE Fin BETWEEN @Fechai AND @Fechaf AND EstatusNivel=7
                 GROUP BY Trabajo.IdUsuario) AS T
            ON T.IdUsuario = TGUsers.dbo.AspNetUsers.Id
			LEFT JOIN 
			    (SELECT IdUsuario, IdOrden FROM 
			    Trabajo
				WHERE Fin BETWEEN @Fechai AND @Fechaf
			    GROUP BY IdUsuario, IdOrden) AS A
			LEFT JOIN OrdenEstatus ON OrdenEstatus.IdOrden = A.IdOrden
			ON A.IdUsuario = T.IdUsuario
            LEFT JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id
            LEFT JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetUserRoles.RoleId = TGUsers.dbo.AspNetRoles.Id
            WHERE TGUsers.dbo.AspNetRoles.NormalizedName = 'FV-STAFF-TALLER' AND OrdenEstatus.EstatusNivel=7
			GROUP BY TGUsers.dbo.AspNetUsers.UserName, HorasTrabajadas
			
          ;", new { Fechai = fechai, Fechaf = fechaf });

        }

    }
}
