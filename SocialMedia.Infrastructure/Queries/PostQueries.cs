using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        public static string PostComentadosUsuariosActivos = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComentarios
                    FROM Post p
                    JOIN Comment c ON p.Id = c.PostId
                    JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1        
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComentarios DESC;            
                    ";



        //  Usuarios que han comentado en sus propios posts
        public static string UsuariosComentariosPropiosPosts = @"
    SELECT DISTINCT 
        u.FirstName,
        u.LastName, 
        u.Email
    FROM [User] u
    JOIN Post p ON u.Id = p.UserId
    JOIN Comment c ON p.Id = c.PostId AND u.Id = c.UserId
    WHERE u.IsActive = 1;";

        //  Usuarios que nunca han comentado
        public static string UsuariosSinComentarios = @"
    SELECT 
        u.FirstName,
        u.LastName, 
        u.Email
    FROM [User] u
    LEFT JOIN Comment c ON u.Id = c.UserId
    WHERE c.Id IS NULL 
        AND u.IsActive = 1;";

        // Comentarios realizados 3 meses atrás por usuarios mayores de 25 años
        public static string ComentariosRecientesUsuariosMayores = @"
    SELECT 
        c.Id AS IdComment,
        c.Description AS CommentDescription,
        u.FirstName,
        u.LastName,
        DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) AS Edad
    FROM Comment c
    JOIN [User] u ON c.UserId = u.Id
    WHERE c.Date >= DATEADD(MONTH, -3, GETDATE())
        AND c.Date <= GETDATE()
        AND DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) > 25
        AND u.IsActive = 1
        AND c.IsActive = 1;";

        //  Posts sin comentarios de usuarios activos
        public static string PostsSinComentariosActivos = @"
    SELECT 
        p.Id AS IdPost,
        p.Description AS PostDescription,
        p.Date AS PostDate
    FROM Post p
    LEFT JOIN Comment c ON p.Id = c.PostId AND c.IsActive = 1
    LEFT JOIN [User] u ON c.UserId = u.Id AND u.IsActive = 1
    WHERE c.Id IS NULL;";


        //  Posts con comentarios de usuarios menores de edad
        public static string PostsComentariosMenoresEdad = @"
    SELECT 
        p.Id AS IdPost,
        p.Description AS PostDescription,
        COUNT(c.Id) AS CantidadComentariosMenores
    FROM Post p
    JOIN Comment c ON p.Id = c.PostId
    JOIN [User] u ON c.UserId = u.Id
    WHERE DATEDIFF(YEAR, u.DateOfBirth, GETDATE()) < 18
        AND c.IsActive = 1
        AND u.IsActive = 1
    GROUP BY p.Id, p.Description;";



    }
}
