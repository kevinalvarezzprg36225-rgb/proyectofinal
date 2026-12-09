/*
 * Created by SharpDevelop.
 * User: CC2_PC13
 * Date: 08/12/2026
 * Time: 07:50 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace proyecto_Final_de_German
{
	/// <summary>
	/// Description of frmUsuarios.
	/// </summary>
	public partial class frmUsuarios : Form
	{	private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\datos.mdb";
		public frmUsuarios()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			CargarDatos();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		private void CargarDatos()
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try 
				{
					conn.Open();
					string query="SELECT Id,Usuario, Clave FROM Usuarios";
					OleDbDataAdapter da = new OleDbDataAdapter(query,conn);
					DataTable dt = new DataTable();
					da.Fill(dt);
					dgvUsuarios.DataSource = dt;
		}
		catch (Exception ex) 
		{
		    MessageBox.Show("Error de Conexión con la base de datos:\n"+ ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
		}
	}
}
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) && string.IsNullOrWhiteSpace(txtClave.Text) && string.IsNullOrWhiteSpace(txtID.Text))
				MessageBox.Show("No hay nada para borrar");
			else
			{
				txtClave.Clear();
				txtID.Clear();
				txtUsuario.Clear();
			}
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
			{
				MessageBox.Show("Completa usuario y contraseña", " Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "INSERT INTO Usuarios ( usuario,Clave) VALUES (?,?)";
					using ( OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave",txtClave.Text.Trim());
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario registrado correctamente","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al guardar:\n" + ex.Message, "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
			}			
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			txtID.ReadOnly=false;
			if(string.IsNullOrWhiteSpace(txtID.Text))
			{
				MessageBox.Show("Selecciona un usuario de la tabla", " Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "UPDATE Usuarios SET usuario = ?, Clave = ? WHERE Id = ?";
					using ( OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						//El orden debe coincidir exactamente con los ? de arriba
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave",txtClave.Text.Trim());
						cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario actualizado","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos();
					}
			}
			catch (Exception ex)
			{
					MessageBox.Show("Error al actualizar:\n" + ex.Message, "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
			}
		}
	}
		private void LimpiarCampos()
		{
			txtID.Clear();
			txtClave.Clear();
			txtUsuario.Clear();
			txtUsuario.Focus();
		 }
		
		void DgvUsuariosCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if(e.RowIndex >=0)
			{
				DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
				txtID.Text = fila.Cells["Id"].Value.ToString();
				txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
				txtClave.Text = fila.Cells["Clave"].Value.ToString();
			}
		}
		}
	}
