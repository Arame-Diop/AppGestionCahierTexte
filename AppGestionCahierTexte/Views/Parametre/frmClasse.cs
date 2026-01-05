using AppGestionCahierTexte.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Vieuw.Parametre
{
    public partial class frmClasse : Form
    {
        BdCahierTexteContext db = new BdCahierTexteContext();

        private void Effacer()
        {
           txtLibelle.Text=string.Empty;
            cbbAnneAcademique.Text = string.Empty;
            cbbAnneAcademique.DataSource = db.AnneesAcademiques.ToList();
            cbbAnneAcademique.Text = "LibelleAnneeAcademique";
            cbbAnneAcademique.ValueMember = "ValueAnneeAcademique";
            dgClasse.DataSource = db.Classes.ToList();
            txtLibelle.Focus();


        }
    
          
        public frmClasse()
            
        {
            InitializeComponent();
        }

       

        private void BtnAjouter_Click(object sender, EventArgs e, int? selectedValue)
        {
            Classe c= new Classe();
            c.LibelleClasse = txtLibelle.Text;
            c.IdAnneeAcademique = selectedValue;
            c.IdAnneeAcademique = int.Parse(cbbAnneAcademique.SelectedValue.ToString());
            db.Classes.Add(c);
            db.SaveChanges();
            Effacer();
        }

     
        private void FrmClasse_Load(object sender, EventArgs e)
        {
            Effacer();

        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgClasse.CurrentRow.Cells[0].Value.ToString());
            var c=db.Classes.Find(id);
            c.LibelleClasse = txtLibelle.Text;
            
            c.IdAnneeAcademique = int.Parse(cbbAnneAcademique.SelectedValue.ToString());
           
            db.SaveChanges();
            Effacer();
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            int ? id = int.Parse (dgClasse.CurrentRow.Cells[0].Value.ToString());
            var c = db.Classes.Find(id);
            c.LibelleClasse = txtLibelle.Text;
            c.IdAnneeAcademique = int.Parse(cbbAnneAcademique.SelectedValue.ToString());
           
            db.SaveChanges();
            Effacer();
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgClasse.CurrentRow.Cells[0].Value.ToString());
            var c = db.Classes.Find(id);
            db.Classes.Remove(c);
            db.SaveChanges();
            Effacer();




        }

        private void BtnSelectionner_Click(object sender, EventArgs e)
        {
            txtLibelle.Text = dgClasse.CurrentRow.Cells[1].Value.ToString();
            cbbAnneAcademique.SelectedValue = dgClasse.CurrentRow.Cells[2].Value;
        }
    }
}
