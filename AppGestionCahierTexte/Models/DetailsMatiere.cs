using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Models
{
    public class DetailsMatiere
    {

        [Key]
        public int IdDetailsMatiere { get; set; }

        [Required, MaxLength(250)]

        public string ContenuDetailsMatiere { get; set; }
        public int MatiereId { get; set; } 

        [ForeignKey("MatiereId")]
        public Matiere Matiere { get; set; }
    }
}
