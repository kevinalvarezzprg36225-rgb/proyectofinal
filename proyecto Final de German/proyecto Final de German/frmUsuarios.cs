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
					string query="SELECT Id,Usuario, Contraseña FROM datos";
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
			else{
				LimpiarCampos();
			}
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
			{
				MessageBox.Show("Completa Usuario y Contraseña", " Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "INSERT INTO datos ( Usuario,Contraseña) VALUES (?,?)";
					using ( OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña",txtClave.Text.Trim());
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
					string query = "UPDATE datos SET usuario = ?, Contraseña = ? WHERE Id = ?";
					using ( OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						//El orden debe coincidir exactamente con los ? de arriba
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña",txtClave.Text.Trim());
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
				txtClave.Text = fila.Cells["Contraseña"].Value.ToString();
			}
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtID.Text))
             {
                 MessageBox.Show("Selecciona un usuario de la tabla primero","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                 return;
             }
             DialogResult confirmacion = MessageBox.Show("¿Seguro que deseas eliminar este usuario?","Conformar",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
             if(confirmacion == DialogResult.No)
                 return;
             using(OleDbConnection conn = new OleDbConnection(cadenaConexion))
             {
                 try
                 {
                     conn.Open();
                     string query = "DELETE FROM datos WHERE Id = ?";
                     using(OleDbCommand cmd = new OleDbCommand(query,conn))
                     {
                         cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
                         cmd.ExecuteNonQuery();
                         MessageBox.Show("Usuario eliminado","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
                         LimpiarCampos();
                         CargarDatos();
                     }
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show("Error al eliminar:\n"+ ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                 }
             }
         }
		
		
		
		void BtnBuscarClick(object sender, EventArgs e)
		{
			string consulta = "SELECT * FROM datos WHERE Id = ?";
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
   	 		try
    		{
        		conn.Open();
        		OleDbCommand comando = new OleDbCommand(consulta, conn);
        		comando.Parameters.AddWithValue("?", txtID.Text);
        		OleDbDataReader lector = comando.ExecuteReader();
        		if (lector.Read())
        		{
           		 txtUsuario.Text = lector["Usuario"].ToString();
            	 txtClave.Text = lector["Contraseña"].ToString();
        		}
        		else
        		{
            		MessageBox.Show("Ingrese porfavor un ID para poder encontrar al usuario :3 .");
            		txtUsuario.Clear();
            		txtClave.Clear();
        		}
       			 lector.Close();
        		 conn.Close();
    }
    catch (Exception error)
    {
        MessageBox.Show("Error al buscar: " + error.Message);	    
		
		
	}
	}
}
		
		void BtnRegresarClick(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
	

