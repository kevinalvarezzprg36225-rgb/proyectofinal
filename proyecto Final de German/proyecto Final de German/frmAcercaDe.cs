/*
 * Created by SharpDevelop.
 * User: CC2_PC13
 * Date: 08/12/2026
 * Time: 07:49 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_Final_de_German
{
	/// <summary>
	/// Description of frmAcercaDe.
	/// </summary>
	public partial class frmAcercaDe : Form
	{
		public frmAcercaDe()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void PictureBox1Click(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			frmMenuPrincipal menu=new frmMenuPrincipal();
			menu.Show();
			this.Hide();
		}
	}
}
