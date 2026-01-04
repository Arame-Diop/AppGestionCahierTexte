using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppGestionCahierTexte.Models
{
    public class BdCahierTexteContext: DbContext
    {
public BdCahierTexteContext() : base("connCahierdetexte")
        {


        }
        public DbSet<Matiere> Matieres { get; set; }
    }


}

