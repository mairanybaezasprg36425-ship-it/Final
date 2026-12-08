/*
 * Creado por SharpDevelop.
 * Usuario: elmak
 * Fecha: 07/12/2026
 * Hora: 07:38 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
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
		
		void Label2Click(object sender, EventArgs e)
		{
			
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			
			if(txtContraseña.Text == "1234" && txtUsuario.Text == "Tu_Usuario")
			{
				MDI f=new MDI();
				f.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("LA CONTRASEÑA Y EL NOMBRE DE USUARIO SON INCORRECTOS");
			}
		}
		
		void LblUsuarioClick(object sender, EventArgs e)
		{
			
		}
	}
}
