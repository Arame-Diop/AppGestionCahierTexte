using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Models
{
    public class ChefDepartement
    {

        [Key]
        public int IdChefDepartement { get; set; }

        [Required, MaxLength(80)]
        public string NomChefDepartement { get; set; }

        [Required, MaxLength(80)]
        public string PrenomChefDepartement { get; set; }

        [Required, MaxLength(80)]
        public string EmailChefDepartement { get; set; }

        [Required, MaxLength(15)]
        public string TelephoneChefDepartement { get; set; }

        [Required, MaxLength(20)]

        public string IdentifiantChefDepartement { get; set; }

        [Required, MaxLength(300)]
        public string MotDePasseChefDepartement { get; set; }
    }
}
