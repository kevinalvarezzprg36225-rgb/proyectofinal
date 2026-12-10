/*
 * Creado por SharpDevelop.
 * Usuario: zavala
 * Fecha: 08/12/2026
 * Hora: 07:19 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_Final_de_German
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\datos.mdb";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor ingrese usuario o contraseña.","AMENAZA",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			//consular nuestro access
			using(OleDbConnection conn=new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM datos WHERE Usuario=? AND contraseña=?";
						using (OleDbCommand cmd=new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario",txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña",txtContraseña.Text.Trim());
						//ExecuteScalarevalue el numero de coincidencias encontradas
						int coincidencias=Convert.ToInt32(cmd.ExecuteScalar());
						 if(coincidencias > 0)
                          {
                              MessageBox.Show("¡Bienvenido al sistema, "+ txtUsuario.Text+" !", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                              frmMenuPrincipal menu = new frmMenuPrincipal();
                              menu.Show();
                              this.Hide();
                          }
                          else
                          {
                              MessageBox.Show("Usuario o Contraseña incorrecto ", "Acceso Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                          }
                     }
                 }
                 catch (Exception ex)
                 {
                    MessageBox.Show("Error de conexion con la base de datos:\n"+ ex.Message, "Error Crítico",MessageBoxButtons.OK, MessageBoxIcon.Error);
                 }
             }
		}
		
		
		
		void Button1Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
