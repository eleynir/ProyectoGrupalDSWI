using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace proyectoAquije.Models
{
    public class UsuarioModel
    {
        [Required(ErrorMessage = "Este campo es obligatorio")]
        public int id { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        [StringLength(50, ErrorMessage ="Màximo 50 caracteres")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        [StringLength(50, ErrorMessage = "Màximo 50 caracteres")]
        [EmailAddress(ErrorMessage ="Correo electrònico invàlido")]
        public string correo { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        [StringLength(50, MinimumLength =4,ErrorMessage = "La contraseña debe tener entre 4 a 50 caracteres")]
        public string clave { get; set; }

        [Display(Name = "Fecha de registro")]

        public DateTime fechaRegistro { get; set; } = DateTime.Now;
    }
}
