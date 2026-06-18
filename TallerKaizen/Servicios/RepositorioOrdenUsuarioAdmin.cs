using Dapper;
using Microsoft.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Net.NetworkInformation;
using TallerKaizen.Filtros;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioOrdenUsuarioAdmin
    {
        Task<IEnumerable<OrdenAdminView>> ConsultarOrdenes(FiltroOrden filtroOrden);
        Task<IEnumerable<OrdenAdminView>> ConsultarOrdenesPorNomina(string nomina, FiltroOrden filtroOrden);
        Task<IEnumerable<ReporteDto>> ConsultarReporte(DateTime fechai, DateTime fechaf);
    }


    public class RepositorioOrdenUsuarioAdmin: IRepositorioOrdenUsuarioAdmin
    {
        private readonly string connectionString;

        public RepositorioOrdenUsuarioAdmin(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<OrdenAdminView>> ConsultarOrdenes(FiltroOrden filtroOrden)
        {
            using var connection = new SqlConnection(connectionString);


            return await connection.QueryAsync<OrdenAdminView>(@"
             SELECT OrdenUsuario.IdUsuario, OrdenUsuario.IdOrden AS IdOrden, Codigo, Titulo, TipoRequerimiento.Nombre AS TipoRequerimiento, 
             OrdenUsuario.FechaAlta, FechaRequerida, Nivel3, OrdenUsuario.IdUsuario, TGUsers.dbo.AspNetUsers.UserName AS Usuario,
             ROUND(HorasHombre, 1) AS HorasHombre, ISNULL(Asignacion.Responsable,'') AS Responsable, FechaEstimaEntrega, FechaRealEntrega, EstatusNivel.Nombre AS Estatus,
             ISNULL(Trabajo.HorasTrabajadas, 0) AS HorasTrabajadas, EstatusNivel.Nivel As EstatusNivel
             FROM OrdenUsuario
             INNER JOIN TGUsers.dbo.AspNetUsers
             ON TGUsers.dbo.AspNetUsers.Id = OrdenUsuario.IdUsuario       
	         LEFT JOIN (SELECT Orden_Area.IdOrden, STRING_AGG(Area.Nivel3, ',') AS Nivel3 FROM Orden_Area INNER JOIN Area ON Area.Id = Orden_Area.IdArea
			 GROUP BY Orden_Area.IdOrden) Area ON Area.IdOrden = OrdenUsuario.IdOrden
	         LEFT JOIN OrdenResponsable ON OrdenResponsable.IdOrden = OrdenUsuario.IdOrden
	         LEFT JOIN 
			 (SELECT OrdenAsignacion.IdOrden, STRING_AGG(TGUsers.dbo.AspNetUsers.UserName,',') AS Responsable FROM OrdenAsignacion 
			 INNER JOIN OrdenResponsable ON OrdenAsignacion.IdOrden = OrdenResponsable.IdOrden 
             INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = OrdenAsignacion.IdUsuario 
             GROUP BY OrdenAsignacion.IdOrden) 
			 Asignacion ON Asignacion.IdOrden = OrdenResponsable.IdOrden
	         LEFT JOIN TipoRequerimiento ON TipoRequerimiento.Id = OrdenUsuario.IdTipoRequerimiento
	         LEFT JOIN OrdenEstatus ON OrdenUsuario.IdOrden = OrdenEstatus.IdOrden
			 INNER JOIN EstatusNivel ON EstatusNivel.Nivel = OrdenEstatus.EstatusNivel
             LEFT JOIN (SELECT IdOrden, CAST(SUM(DATEDIFF(SECOND, Inicio, Fin))/3600.0 AS DECIMAL(10,1)) HorasTrabajadas FROM Trabajo GROUP BY IdOrden) Trabajo ON Trabajo.IdOrden = OrdenUsuario.IdOrden
             WHERE (@Estatus IS NULL OR OrdenEstatus.EstatusNivel = @Estatus) ORDER BY IdOrden DESC
             ;", new { Estatus = filtroOrden?.EstatusNivel}
                );  
        }

        public async Task<IEnumerable<OrdenAdminView>> ConsultarOrdenesPorNomina(string idUsuario, FiltroOrden filtroOrden)
        {
            using var connection = new SqlConnection(connectionString);


            return await connection.QueryAsync<OrdenAdminView>(@"
             SELECT OrdenUsuario.IdOrden AS IdOrden, Codigo, Titulo, TipoRequerimiento.Nombre AS TipoRequerimiento, 
             OrdenUsuario.FechaAlta, FechaRequerida, Nivel3, OrdenUsuario.IdUsuario, TGUsers.dbo.AspNetUsers.UserName AS Usuario,
             HorasHombre, ISNULL(OA.UserName,'') AS Responsable, FechaEstimaEntrega, FechaRealEntrega, EstatusNivel.Nombre AS Estatus, 
             EstatusNivel.Nivel AS EstatusNivel, ISNULL(Trabajo.HorasTrabajadas,0) AS HorasTrabajadas, ISNULL(Trabajo.TienePendientes, 0) AS TienePendientes
            
             FROM OrdenUsuario
             INNER JOIN TGUsers.dbo.AspNetUsers
             ON TGUsers.dbo.AspNetUsers.Id = OrdenUsuario.IdUsuario       
	         LEFT JOIN (SELECT Orden_Area.IdOrden, STRING_AGG(Area.Nivel3, ',') AS Nivel3 FROM Orden_Area INNER JOIN Area ON Area.Id = Orden_Area.IdArea
			 GROUP BY Orden_Area.IdOrden) Area ON Area.IdOrden = OrdenUsuario.IdOrden
	         LEFT JOIN OrdenResponsable ON OrdenResponsable.IdOrden = OrdenUsuario.IdOrden
	         LEFT JOIN 
			 (SELECT IdOrden, IdUsuario,UserName FROM OrdenAsignacion INNER JOIN TGUsers.dbo.AspNetUsers 
             ON TGUsers.dbo.AspNetUsers.Id = OrdenAsignacion.IdUsuario WHERE IdUsuario=@IdUsuario) OA
			 ON OA.IdOrden = OrdenResponsable.IdOrden LEFT JOIN TipoRequerimiento ON TipoRequerimiento.Id = OrdenUsuario.IdTipoRequerimiento
	         LEFT JOIN OrdenEstatus ON OrdenUsuario.IdOrden = OrdenEstatus.IdOrden
			 INNER JOIN EstatusNivel ON EstatusNivel.Nivel = OrdenEstatus.EstatusNivel
             LEFT JOIN (SELECT IdOrden, IdUsuario,
		     ISNULL(MAX(CASE WHEN Trabajo.Fin IS NULL THEN 1 ELSE 0 END), 0) AS TienePendientes,
             CAST(SUM(DATEDIFF(SECOND, Inicio, Fin))/3600.0 AS DECIMAL(10,1)) HorasTrabajadas FROM Trabajo 
             WHERE IdUsuario= @IdUsuario GROUP BY IdOrden, IdUsuario) Trabajo ON Trabajo.IdOrden = OrdenUsuario.IdOrden
             WHERE (@Estatus IS NULL OR OrdenEstatus.EstatusNivel = @Estatus) 
             AND (OA.IdUsuario=@IdUsuario OR Trabajo.IdUsuario= @IdUsuario)
             ORDER BY IdOrden DESC;
             ;", 
                new { Estatus = filtroOrden?.EstatusNivel, IdUsuario=idUsuario }
                );
        }

        public async Task<IEnumerable<ReporteDto>> ConsultarReporte(DateTime fechai, DateTime fechaf)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<ReporteDto>(@"
            SELECT  OU.IdOrden, OU.Codigo, OU.Titulo, D.SubNombre AS Departamento, STRING_AGG(A.Nivel3,', ') AS Area, OU.FechaAlta AS FechaSolicitud,
            HT.FechaInicioActividad, HT.FechaFinActividad, E.Nombre AS Estatus, E.FechaCambio, E.Nivel AS NivelEstatus, 
            ORE.Seguridad, ORE.Calidad, ORE.Entrega, ORE.Costo,
            ORE.Seguridad + ORE.Calidad + ORE.Entrega + ORE.Costo AS Prioridad, U.UserName AS Solicitante,
            OAS.Responsable, ORE.HorasHombre, CostoFabricacion, CostoProveedor, HT.HorasTrabajo
            FROM OrdenUsuario OU 
            LEFT JOIN Departamento D ON D.Id = OU.IdDepartamento
            LEFT JOIN Orden_Area OA ON OA.IdOrden = OU.IdOrden
            LEFT JOIN Area A ON A.Id = OA.IdArea
			LEFT JOIN (SELECT IdOrden, Nivel, EstatusNivel.Nombre, FechaCambio FROM OrdenEstatus 			
			INNER JOIN EstatusNivel ON EstatusNivel.Id = OrdenEstatus.EstatusNivel) E ON E.IdOrden = OU.IdOrden             
			LEFT JOIN 
			OrdenResponsable ORE ON ORE.IdOrden = OU.IdOrden            
			LEFT JOIN TGUsers.dbo.AspNetUsers U ON U.Id = OU.IdUsuario
            LEFT JOIN 
			(SELECT IdOrden, STRING_AGG(TGUsers.dbo.AspNetUsers.UserName,', ') AS Responsable FROM OrdenAsignacion 
				LEFT JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id=OrdenAsignacion.IdUsuario
			GROUP BY IdOrden) AS OAS ON ORE.IdOrden = OAS.IdOrden
            LEFT JOIN (SELECT  IdOrden, CAST(SUM(DATEDIFF(SECOND, Inicio, Fin))/3600.0 AS DECIMAL(10,1)) AS HorasTrabajo,
			MIN(Inicio) AS FechaInicioActividad, MAX(Inicio) AS FechaFinActividad
			FROM Trabajo GROUP BY IdOrden ) AS HT ON HT.IdOrden = OU.IdOrden
			WHERE OU.FechaAlta BETWEEN @FechaInicial AND @FechaFinal
            GROUP BY OU.IdOrden, OU.Codigo, OU.Titulo, D.SubNombre, OU.FechaAlta,
		     E.Nombre, E.Nivel, E.FechaCambio, HT.FechaInicioActividad, HT.FechaFinActividad,
		     ORE.Seguridad, ORE.Calidad, ORE.Entrega, ORE.Costo, U.UserName, ORE.HorasHombre, 
			 CostoFabricacion, CostoProveedor, HT.HorasTrabajo, OAS.Responsable

            ", new { FechaInicial = fechai, FechaFinal = fechaf });
        }



    }


}
