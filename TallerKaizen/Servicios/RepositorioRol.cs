using Dapper;
using Microsoft.Data.SqlClient;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioRol
    {
        Task<IEnumerable<Rol>> ObtenerRoles();
    }

    public class RepositorioRol: IRepositorioRol
    {
        private readonly string connectionString;

        public RepositorioRol(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task<IEnumerable<Rol>> ObtenerRoles()
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<Rol>(@"
            SELECT Id, Name AS Nombre FROM TGUsers.dbo.AspNetRoles WHERE NormalizedName IN 
            ('FV-ADMIN','FV-STAFF-TALLER','FV-SV-TALLER','FV-USUARIO-TALLER')
            ;");
        }

        public async Task<Rol> ObtenerRolUsuarioPorId(string idUser, int idRol)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Rol>(@"
             SELECT TGUsers.dbo.AspNetRoles.Id AS Id, TGUsers.dbo.AspNetRoles.Name AS Nombre FROM TGUsers.dbo.AspNetRoles
             INNER JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.RoleId = TGUsers.dbo.AspNetRoles.Id
             INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = TGUsers.dbo.AspNetUserRoles.UserId
             WHERE TGUsers.dbo.AspNetUsers.Id =@idUser AND TGUsers.dbo.AspNetRoles.Id=@idRol
                ;", new { idUser, idRol });
        }




    }
}
