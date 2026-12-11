using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL
{
	public partial class MainForm : Form
	{
		private string cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Sistema.mdb;";
		
		public MainForm()
		{
			InitializeComponent();
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			// 1. Validar que los campos no estén vacíos
			if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor ingrese usuario y contraseña.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			// 2. Conectar y consultar en Access
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND clave=?";
					
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave", txtContraseña.Text.Trim());
						
						// ExecuteScalar devuelve el número de coincidencias encontradas
						int coincidencias = Convert.ToInt32(cmd.ExecuteScalar());
						
						if (coincidencias > 0)
						{
							MessageBox.Show("¡Bienvenido al sistema, " + txtUsuario.Text + "!", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
							
							// CORRECCIÓN AQUÍ: Tipo -> Nombre = new Tipo();
							MDI M = new MDI();
							M.Show();
							this.Hide();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error de conexión con la base de datos:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}
