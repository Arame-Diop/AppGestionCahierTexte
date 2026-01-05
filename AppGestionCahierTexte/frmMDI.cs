using AppGestionCahierTexte.Vieuw.Parametre;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace AppGestionCahierTexte
{
    public partial class frmMDI : Form
    {
        public frmMDI()
        {
            InitializeComponent();
        }

        private void MatiereToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //fermer();
            frmMatiere f = new frmMatiere();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void ClassesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //fermer();
            frmClasse f = new frmClasse();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void AnneesAcademiquesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fermer();
            frmAnne_Academique f = new frmAnne_Academique();
            f.MdiParent = this;
            f.Show();
            f .WindowState = FormWindowState.Maximized;

        }

        private void SeDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConnexion f = new FrmConnexion();
            f.Show();
            this.Close();
        }

        private void QuitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Fermer()
        {
            Form[] charr = this.MdiChildren;

            //For each child form set the window state to Maximized 
            

            foreach (Form chform in charr)
            {
                //chform.WindowState = FormWindowState.Maximized;
                chform.Close();
            }
        }

        private void FrmMDI_Load(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            this.Width = myComputer.Screen.Bounds.Width;
            this.Height = myComputer.Screen.Bounds.Height;
            this.Location = new Point(0, 0);
        }

        private class FrmConnexion
        {
            internal void Show()
            {
                throw new NotImplementedException();
            }
        }

        private class frmMatiere
        {
            public frmMDI MdiParent { get; internal set; }
            public FormWindowState WindowState { get; internal set; }

            internal void Show()
            {
                throw new NotImplementedException();
            }
        }
    }
}
