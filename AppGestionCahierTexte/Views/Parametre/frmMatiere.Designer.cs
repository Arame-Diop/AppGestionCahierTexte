using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Vieuw.Parametre
{
    partial class FrmMatiere
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public FormWindowState WindowState { get; internal set; }
        public frmMDI MdiParent { get; internal set; }
        public SizeF AutoScaleDimensions { get; private set; }
        public AutoScaleMode AutoScaleMode { get; private set; }
        public Size ClientSize { get; private set; }
        public bool ControlBox { get; private set; }
        public string Name { get; private set; }
        public string Text { get; private set; }
        public EventHandler Load { get; private set; }

        internal void Show()
        {
            throw new NotImplementedException();
        }
    }
}




