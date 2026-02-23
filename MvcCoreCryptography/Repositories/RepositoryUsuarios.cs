using Microsoft.EntityFrameworkCore;
using MvcCoreCryptography.Data;
using MvcCoreCryptography.Helpers;
using MvcCoreCryptography.Models;

namespace MvcCoreCryptography.Repositories
{
    public class RepositoryUsuarios
    {
        private UsuariosContext context;

        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }

        private async Task<int> GetMaxidUsuarioasync()
        {
            if(this.context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuarios.MaxAsync(z => z.Idusuario) + 1;
            }
        }

        public async Task RegisteruserAsync(string nombre, string email, string imagen, string password)
        {
            Usuario user = new Usuario();
            user.Idusuario = await this.GetMaxidUsuarioasync();
            user.Nombre = nombre;
            user.Imagen = imagen;
            user.Email = email;
            //cada usuario tendra un salt diferente
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        //Necesitamos un metodo para validar al usuario
        //meidante su login y su password
        //para la validacion de usuarios siempre debemos hacerlo
        //mediante camos UNIQUE: (correo, username...)

        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            var consulta = from datos in this.context.Usuarios
                           where datos.Email == email select datos;

            Usuario user = await consulta.FirstOrDefaultAsync();
            if(user == null)
            {
                return null;
            }
            else
            {
                //Necesitamos el SALT del usuario
                string salt = user.Salt;
                //Ciframos password con su salt a nivel de byte[]
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //Recuperamos los bytes[] del password de la BBDD
                byte[] passBytes = user.Password;
                bool response = HelperTools.CompareArrays(temp, passBytes);

                if(response == true)
                {
                    return user;
                }
                else
                {
                    return null;
                }

            }

        }

    }
}
