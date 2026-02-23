using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCoreCryptography.Models
{
    [Table("USERS")]
    public class Usuario
    {
        [Key]
        [Column("IDUSUARIO")]
        public int Idusuario { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("EMAIL")]
        public string Email { get; set; }

        [Column("IMAGEN")]
        public string Imagen { get; set; }

        [Column("SALT")]
        public string Salt { get; set; }

        //la mayor ventaja en que EF directamente convierte VARBINARY, BLOB A BYTE[]
        [Column("PASS")]
        public byte[] Password { get; set; }

    }
}
