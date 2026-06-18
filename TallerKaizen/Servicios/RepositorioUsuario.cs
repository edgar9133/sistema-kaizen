using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using TallerKaizen.Models;

namespace TallerKaizen.Servicios
{

    public interface IRepositorioUsuario
    {
        Task<UsuarioResponse> ValidarUsuario(string nomina);
        Task<List<UsuarioTallerAsignar>> ObtenerUsuariosTaller();
        Task<IEnumerable<Usuario>> ObtenerUsuarios();
        Task<Usuario> ObtenerUsuarioPorId(string nomina);
        Task Actualizar(Usuario modelo);
        Task Crear(Usuario modelo);
        Task Eliminar(string nomina);
        Task<bool> UsuarioExiste(string nomina);
        Task<bool> ValidarOrdenAsignada(string nomina);
        Task<bool> ValidarAdmin(string nomina);
        Task<Usuario> ObtenerAdminTaller();
        Task<string> ObtenerId(string userName);
        Task<Usuario> ObtenerUsuarioPorNombre(string userName);
    }

    public class RepositorioUsuario: IRepositorioUsuario
    {
        private readonly string connectionString;

        public RepositorioUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            
        }

        public async Task<UsuarioResponse>  ValidarUsuario(string userName)
        {
            using var connection = new SqlConnection(connectionString);
            var normalizedUserName = userName.ToUpperInvariant();

            var usuario = await connection.QueryFirstOrDefaultAsync<UsuarioResponse>(@"
                     SELECT TGUsers.dbo.AspNetUsers.Id, TGUsers.dbo.AspNetUsers.UserName, TGUsers.dbo.AspNetRoles.Name AS Rol,
                        TGUsers.dbo.AspNetUsers.Email, TGUsers.dbo.AspNetUsers.PasswordHash FROM TGUsers.dbo.AspNetUsers 
                        LEFT JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id 
                        LEFT JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetRoles.Id = TGUsers.dbo.AspNetUserRoles.RoleId                   
                        WHERE TGUsers.dbo.AspNetUsers.NormalizedUserName = @normalizedUserName
                        AND NormalizedName IN ('FV-ADMIN','FV-STAFF-TALLER','FV-SV-TALLER','FV-USUARIO-TALLER')
                    ;", new { normalizedUserName });

            return usuario;

        }

        public async Task<bool> ValidarOrdenAsignada(string idUser)
        {
            using var connection = new SqlConnection(connectionString);

            var respuesta = await connection.ExecuteScalarAsync<bool>(@"
            SELECT CASE 
                WHEN EXISTS (
                    SELECT 1
                    FROM OrdenAsignacion
                    INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = OrdenAsignacion.IdUsuario 
                    WHERE TGUsers.dbo.AspNetUsers.Id = @idUser
                )
                THEN 1 ELSE 0
            END", new { idUser });

            return respuesta;
        }

        public async Task<bool> ValidarAdmin(string idUser)
        {
            using var connection = new SqlConnection(connectionString);

            var respuesta = await connection.ExecuteScalarAsync<bool>(@"
                SELECT CASE 
                    WHEN EXISTS (
                        SELECT 1 
                        FROM TGUsers.dbo.AspNetUsers 
						INNER JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id
						INNER JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetRoles.Id = TGUsers.dbo.AspNetUserRoles.RoleId
                        WHERE TGUsers.dbo.AspNetUsers.Id = @idUser AND TGUsers.dbo.AspNetRoles.NormalizedName = 'FV-ADMIN' 
                    ) 
                    THEN 1 
                    ELSE 0 
                END",
                new { idUser });

            return respuesta;
        }


        public async Task<List<UsuarioTallerAsignar>> ObtenerUsuariosTaller()
        {
            using var connection = new SqlConnection(connectionString);

            var usuarios = await connection.QueryAsync<UsuarioTallerAsignar>(@"
            SELECT U.Id, U.UserName, R.Name AS Rol,
                ROUND(SUM(
                    CASE 
                        WHEN OrdenEstatus.EstatusNivel IN (4,5,6)
                        THEN ORR.HorasHombre
                        ELSE 0
                    END
                ),1) AS HorasHombre   
            FROM TGUsers.dbo.AspNetUsers U
            INNER JOIN TGUsers.dbo.AspNetUserRoles UR ON UR.UserId = U.Id
            INNER JOIN TGUsers.dbo.AspNetRoles R ON R.Id = UR.RoleId
            LEFT JOIN OrdenAsignacion OA ON OA.IdUsuario = U.Id
            LEFT JOIN OrdenResponsable ORR ON ORR.IdOrden = OA.IdOrden
			LEFT JOIN OrdenEstatus ON OrdenEstatus.IdOrden = ORR.IdOrden
            WHERE R.NormalizedName = 'FV-STAFF-TALLER'          
            GROUP BY U.Id, U.UserName, R.Name
    ");

            return usuarios.ToList();
        }


        public async Task<IEnumerable<Usuario>> ObtenerUsuarios()
        {
            using var connection = new SqlConnection(connectionString);

            var usuarios = await connection.QueryAsync<Usuario>(@"
            SELECT TGUsers.dbo.AspNetUsers.Id, TGUsers.dbo.AspNetUsers.UserName, TGUsers.dbo.AspNetUsers.PasswordHash AS Password, 
            TGUsers.dbo.AspNetUsers.Email, STRING_AGG(TGUsers.dbo.AspNetRoles.Name,', ') As Rol
            FROM TGUsers.dbo.AspNetUsers 
            LEFT JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id
            LEFT JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetRoles.Id = TGUsers.dbo.AspNetUserRoles.RoleId
			GROUP BY TGUsers.dbo.AspNetUsers.Id, TGUsers.dbo.AspNetUsers.UserName, TGUsers.dbo.AspNetUsers.PasswordHash, 
            TGUsers.dbo.AspNetUsers.Email
            ");


            foreach(var usuario in usuarios)
            {
                var departamentos = await connection.QueryAsync<Departamento>(@"
                SELECT Departamento.Id, Departamento.Nombre, 
                Departamento.SubNombre, Departamento.Nomenclatura, Departamento.Estatus, Departamento.FechaAlta, 
                Departamento.FechaAlta FROM Departamento
                INNER JOIN Usuario_Departamento ON Usuario_Departamento.IdDepartamento = Departamento.Id
                INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = Usuario_Departamento.IdUsuario
                WHERE TGUsers.dbo.AspNetUsers.Id = @idUser
                ", new {idUser = usuario.Id});
                usuario.Departamentos = departamentos; 
            }
            

            return usuarios;
        }


        public async Task<Usuario> ObtenerUsuarioPorId(string idUser)
        {
            using var connection = new SqlConnection(connectionString);

            var usuario = await connection.QueryFirstOrDefaultAsync<Usuario>(@"
                SELECT 
                    U.Id, 
                    U.UserName, 
                    U.PasswordHash AS Password, 
                    U.Email, 
                    R.Name AS Rol, 
                    R.Id AS IdRol
                FROM TGUsers.dbo.AspNetUsers U
                LEFT JOIN (
                    SELECT UR.UserId, AR.Id, AR.Name
                    FROM TGUsers.dbo.AspNetUserRoles UR
                    INNER JOIN TGUsers.dbo.AspNetRoles AR ON UR.RoleId = AR.Id
                    WHERE AR.NormalizedName IN ('FV-ADMIN','FV-STAFF-TALLER','FV-SV-TALLER','FV-USUARIO-TALLER')
                ) R ON R.UserId = U.Id
                WHERE U.Id =  @idUser
            ;", new { idUser});
            
            if(usuario != null)
            {
                var departamentos = await connection.QueryAsync<Departamento>(@"
                 SELECT Departamento.Id, Departamento.Nombre, 
                Departamento.SubNombre, Departamento.Nomenclatura, Departamento.Estatus, Departamento.FechaAlta, 
                Departamento.FechaAlta FROM Departamento
                INNER JOIN Usuario_Departamento ON Usuario_Departamento.IdDepartamento = Departamento.Id
				INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = Usuario_Departamento.IdUsuario			    
                WHERE TGUsers.dbo.AspNetUsers.Id  = @idUser
                ;", new { idUser = usuario.Id });

                usuario.Departamentos = departamentos;
            }


            return usuario;
        }


        public async Task<Usuario> ObtenerUsuarioPorNombre(string userName)
        {
            using var connection = new SqlConnection(connectionString);

            var usuario = await connection.QueryFirstOrDefaultAsync<Usuario>(@"
                SELECT 
                    U.Id, 
                    U.UserName, 
                    U.PasswordHash AS Password, 
                    U.Email, 
                    R.Name AS Rol, 
                    R.Id AS IdRol
                FROM TGUsers.dbo.AspNetUsers U
                LEFT JOIN (
                    SELECT UR.UserId, AR.Id, AR.Name
                    FROM TGUsers.dbo.AspNetUserRoles UR
                    INNER JOIN TGUsers.dbo.AspNetRoles AR ON UR.RoleId = AR.Id
                    WHERE AR.NormalizedName IN ('FV-ADMIN','FV-STAFF-TALLER','FV-SV-TALLER','FV-USUARIO-TALLER')
                ) R ON R.UserId = U.Id
                WHERE U.NormalizedUserName = @userName
            ;", new { userName = userName.ToUpperInvariant() });

            if (usuario != null)
            {
                var departamentos = await connection.QueryAsync<Departamento>(@"
                 SELECT Departamento.Id, Departamento.Nombre, 
                Departamento.SubNombre, Departamento.Nomenclatura, Departamento.Estatus, Departamento.FechaAlta, 
                Departamento.FechaAlta FROM Departamento
                INNER JOIN Usuario_Departamento ON Usuario_Departamento.IdDepartamento = Departamento.Id
				INNER JOIN TGUsers.dbo.AspNetUsers ON TGUsers.dbo.AspNetUsers.Id = Usuario_Departamento.IdUsuario			    
                WHERE TGUsers.dbo.AspNetUsers.Id  = @idUser
                ;", new { idUser = usuario.Id });

                usuario.Departamentos = departamentos;
            }


            return usuario;
        }


        public async Task<Usuario> ObtenerAdminTaller()
        {
            using var connection = new SqlConnection(connectionString);

            var usuario = await connection.QueryFirstOrDefaultAsync<Usuario>(@"
            SELECT TGUsers.dbo.AspNetUsers.Id, TGUsers.dbo.AspNetUsers.UserName, TGUsers.dbo.AspNetUsers.PasswordHash, TGUsers.dbo.AspNetUsers.Email, 
            TGUsers.dbo.AspNetRoles.Name As Rol, TGUsers.dbo.AspNetRoles.Id AS IdRol
            FROM TGUsers.dbo.AspNetUsers  
            LEFT JOIN TGUsers.dbo.AspNetUserRoles ON TGUsers.dbo.AspNetUserRoles.UserId = TGUsers.dbo.AspNetUsers.Id
			LEFT JOIN TGUsers.dbo.AspNetRoles ON TGUsers.dbo.AspNetRoles.Id = TGUsers.dbo.AspNetUserRoles.RoleId
            WHERE TGUsers.dbo.AspNetRoles.NormalizedName = 'FV-ADMIN-TALLER'
            ;");

            return usuario;
        }

        public async Task Actualizar(Usuario modelo)
        {

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();
            if(String.IsNullOrEmpty(modelo.Password))
            {
                await connection.ExecuteAsync(
                     @"
                    UPDATE TGUsers.dbo.AspNetUsers SET UserName=@UserName, NormalizedUserName=@NormalizedUserName, 
                    Email=@Email, 
		            NormalizedEmail=@NormalizedEmail
                    WHERE Id=@Id
                    ;",
                    new {
                      modelo.UserName,
                      NormalizedUserName = modelo.UserName.ToUpperInvariant(),
                      modelo.Email,
                      NormalizedEmail = modelo.Email.ToUpperInvariant(),
                      modelo.Id
                    },
                    transaction);
            }
            else
            {
                await connection.ExecuteAsync(
                    @"
                    UPDATE TGUsers.dbo.AspNetUsers SET UserName=@UserName, NormalizedUserName=@NormalizedUserName, 
                    Email=@Email, 
		            NormalizedEmail=@NormalizedEmail, PasswordHash=@Password
                    WHERE Id=@Id
                     ;", new
                    {
                        modelo.UserName,
                        NormalizedUserName = modelo.UserName.ToUpperInvariant(),
                        modelo.Email,
                        NormalizedEmail = modelo.Email.ToUpperInvariant(),
                        modelo.Password,
                        modelo.Id
                    }
                    , transaction);
            }

            await connection.ExecuteAsync(
             @"DELETE FROM Usuario_Departamento WHERE IdUsuario=@Id;",
             modelo, transaction);

            foreach (var dep in modelo.Departamentos)
            {
                await connection.ExecuteAsync(@"
                    INSERT INTO Usuario_Departamento (IdDepartamento, IdUsuario) VALUES (@IdDepartamento, @IdUsuario)
                    ;",
                     new {IdDepartamento=dep.Id, IdUsuario=modelo.Id }, transaction);
            }

 

            var RolIdActual = await connection.QueryFirstOrDefaultAsync<string>(@"
                SELECT UR.RoleId FROM TGUsers.dbo.AspNetUsers AS U
                INNER JOIN TGUsers.dbo.AspNetUserRoles AS UR ON UR.UserId = U.Id
                INNER JOIN TGUsers.dbo.AspNetRoles AS R ON R.Id = UR.RoleId
                WHERE R.NormalizedName IN ('FV-ADMIN','FV-STAFF-TALLER','FV-SV-TALLER','FV-USUARIO-TALLER') AND U.Id=@Id
            ;", new {modelo.Id}, transaction);

            if(RolIdActual != null){
                await connection.ExecuteAsync(@"
                    UPDATE TGUsers.dbo.AspNetUserRoles SET RoleId=@IdRol WHERE UserId=@Id AND RoleId=@RolIdActual
                    ;",
                    new {modelo.Id, modelo.IdRol, RolIdActual}, transaction);
            }
            else
            {
                await connection.ExecuteAsync(@"
                    INSERT INTO TGUsers.dbo.AspNetUserRoles (UserId, RoleId) VALUES (@Id, @IdRol)
                    ;",
                    new { modelo.Id, modelo.IdRol}, transaction);
            }


            transaction.Commit();
        }


        public async Task Eliminar(string idUser)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.ExecuteAsync(
                    @"DELETE FROM TGUsers.dbo.AspNetUsers WHERE Id=@idUser;", new { idUser });
        }

        public async Task Crear(Usuario modelo)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(
                 @"
                    INSERT INTO TGUsers.dbo.AspNetUsers 
                    (Id, UserName, NormalizedUserName, PasswordHash, Email,  NormalizedEmail, EmailConfirmed, 
                    PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount) 
                    VALUES (@Id, @UserName, @NormalizedUserName, @Password, @Email, 
		                    @NormalizedEmail, 1,0,0,1,0)  
                ;", new
                 {
                     modelo.Id,
                     modelo.UserName,
                     modelo.Password,
                     modelo.Email,
                     NormalizedUserName = modelo.UserName.ToUpperInvariant(),
                     NormalizedEmail = modelo.Email.ToUpperInvariant(),
                 }, transaction);


                await connection.ExecuteAsync(
                @"INSERT INTO TGUsers.dbo.AspNetUserRoles (UserId, RoleId) VALUES (@UserId, @IdRol);",
                new
                {
                    IdRol = modelo.IdRol,
                    UserId = modelo.Id,
                },
                transaction);


                foreach (var dep in modelo.Departamentos) 
                {
                        await connection.ExecuteAsync(
                        @"INSERT INTO Usuario_Departamento (IdUsuario, IdDepartamento)
                        VALUES (@IdUsuario, @IdDepartamento)",
                        new
                        {
                            IdUsuario = modelo.Id,
                            IdDepartamento = dep.Id
                        },
                        transaction);
                }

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



        public async Task<bool> UsuarioExiste(string userName)
        {
            using var connection = new SqlConnection(connectionString);
   
            var sql = @"SELECT COUNT(1) FROM TGUsers.dbo.AspNetUsers WHERE NormalizedUserName = @userName";
            var count = await connection.ExecuteScalarAsync<int>(sql, new { userName = userName.ToUpperInvariant() });
            if(count > 1)
            {
                throw new InvalidOperationException($"Corrupción de datos: existen {count} registros para el usuario {userName}.");
            }

            return  count == 1;
        }


        public async Task<string> ObtenerId(string userName)
        {
            using var connection = new SqlConnection(connectionString);
            string userNameNormalize = userName.ToUpperInvariant();
            var sql = @"SELECT Id FROM TGUsers.dbo.AspNetUsers WHERE NormalizedUserName = @userNameNormalize";
            var Id = await connection.QueryFirstOrDefaultAsync<string>(sql, new { userNameNormalize });

            return Id;
        }



    }


   
    
}
