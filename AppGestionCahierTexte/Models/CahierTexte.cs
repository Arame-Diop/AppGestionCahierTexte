using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Models
{
    public class CahierTexte
    {
        [Key]
        public int IdCahierTexte { get; set; }


        public DateTime DateCahierTexte { get; set; }= DateTime.Now;

        [Required, MaxLength(150)]
        public string TitreCahierTexte { get; set; }
        public int IdClasse { get; set; }
        public virtual Classe Classe { get; set; }
        public int IdProfesseur { get; set; }

        public int? IdResponsableClasse  { get; set; }

        [ForeignKey("IdResponsableClasse")]
        public virtual ResponsableClasse ResponsableClasse { get; set; }

        [Required, MaxLength(250)]
        public string DescriptionCahierTexte { get; set; }

        public int?  Annee { get; set; }
    }
}
