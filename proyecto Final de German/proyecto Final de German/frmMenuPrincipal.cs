/*
 * Created by SharpDevelop.
 * User: CC2_PC13
 * Date: 08/12/2026
 * Time: 08:07 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_Final_de_German
{
	/// <summary>
	/// Description of frmMenuPrincipal.
	/// </summary>
	public partial class frmMenuPrincipal : Form
	{
		frmAcercaDe a = null;
		frmUsuarios n = null;
		public frmMenuPrincipal()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			DialogResult re = MessageBox.Show("¿Estas seguro que quieres salir?", "x",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
			if(re == DialogResult.Yes)
			{
				Application.Exit();
			}
		}
		
		void TsbAcercaDeClick(object sender, EventArgs e)
		{	
			if (a == null || a.IsDisposed)
			{
				a = new frmAcercaDe();
				a.MdiParent = this;
				a.WindowState = FormWindowState.Maximized;
				a.Show();
			}
			else
			{
				a.WindowState = FormWindowState.Maximized;
				a.BringToFront();
				a.Activate();
			}
		}
		
		void TsbCerrarSesionClick(object sender, EventArgs e)
		{
			DialogResult R = MessageBox.Show("¿Estas seguro que quieres cerrar sesion?", "x",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
			if(R == DialogResult.Yes)
			{
				MainForm m= new MainForm();
				m.Show();
				this.Hide();
			}
		}
		
		void TsbGestionClick(object sender, EventArgs e)
		{
			if (n == null || n.IsDisposed)
			{
				n = new frmUsuarios();
				n.MdiParent = this;
				n.WindowState = FormWindowState.Maximized;
				n.Show();
			}
			else
			{
				n.WindowState = FormWindowState.Maximized;
				n.BringToFront();
				n.Activate();
			}
		}
	}
}
