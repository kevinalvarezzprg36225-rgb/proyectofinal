/*
 * Created by SharpDevelop.
 * User: CC2_PC13
 * Date: 08/12/2026
 * Time: 07:50 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace proyecto_Final_de_German
{
	/// <summary>
	/// Description of frmUsuarios.
	/// </summary>
	public partial class frmUsuarios : Form
	{
		public frmUsuarios()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) && string.IsNullOrWhiteSpace(txtClave.Text) && string.IsNullOrWhiteSpace(txtID.Text))
				MessageBox.Show("No hay nada para borrar");
		}
		
		void DgvUsuariosCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if(e.RowIndex >= 0)
			{
				DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
				txtID.Text = fila.Cells["Id"].Value.ToString();
				txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
				txtClave.Text = fila.Cells["Clave"].Value.ToString();
			}
		}
		public static string MostrarCuadroBusqueda(string texto, string titulo)
{
    Form ventana = new Form()
    {
        Width = 350,
        Height = 150,
        FormBorderStyle = FormBorderStyle.FixedDialog,
        Text = titulo,
        StartPosition = FormStartPosition.CenterScreen,
        MaximizeBox = false,
        MinimizeBox = false
    };
    Label etiqueta = new Label() { Left = 20, Top = 15, Width = 300, Text = texto };
    TextBox cajaTexto = new TextBox() { Left = 20, Top = 40, Width = 290 };
    Button botonOk = new Button() { Text = "Buscar", Left = 210, Width = 100, Top = 75, DialogResult = DialogResult.OK };
    
    ventana.Controls.Add(etiqueta);
    ventana.Controls.Add(cajaTexto);
    ventana.Controls.Add(botonOk);
    ventana.AcceptButton = botonOk; // Permite buscar presionando Enter

    return ventana.ShowDialog() == DialogResult.OK ? cajaTexto.Text : "";
}

		
		void BtnBuscarClick(object sender, EventArgs e)
		{
			string criterio = MostrarCuadroBusqueda("Escribe el usuario a buscar:", "Buscar Usuario");
    		string conexionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TuBaseDeDatos.accdb;";
    

   			string consulta = "SELECT * FROM Usuarios WHERE Usuario LIKE @busqueda";

    		try
    		{
        		using (OleDbConnection conexion = new OleDbConnection(conexionString))
        		{
            	OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
            		adaptador.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + criterio + "%");

            		DataTable tabla = new DataTable();
            		adaptador.Fill(tabla);
            		dgvUsuarios.DataSource = tabla;

            		if (tabla.Rows.Count == 0)
            		{
                		MessageBox.Show("No se encontraron usuarios con ese nombre.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            		}
        		}
    		}
    		catch (Exception ex)
    		{
        		MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    		}
		}

		}
	}
