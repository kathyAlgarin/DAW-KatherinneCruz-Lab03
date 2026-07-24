using System.ComponentModel.DataAnnotations;

namespace KatherinneCruz_Lab03_SourcingManager.Models
{
    public class CategoriaProveedor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80)]
        public string Nombre { get; set; }
        public ICollection<Proveedor>? Proveedores { get; set; }
    }

}
