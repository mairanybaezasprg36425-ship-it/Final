/*
 * Creado por SharpDevelop.
 * Usuario: elmak
 * Fecha: 07/12/2026
 * Hora: 07:45 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL
{
	/// <summary>
	/// Description of MDI.
	/// </summary>
	public partial class MDI : Form
	{
		public MDI()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		
		
		void ToolStripButton2Click(object sender, EventArgs e)
		{
			Acerca_de A=new Acerca_de();
			A.Show();
			this.Hide();
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{
		    if (MessageBox.Show("¿Estás seguro de que deseas salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		    {
		        Application.Exit();
		    }

		}
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{
			/*CRUD C=new CRUD();
			C.Show();
			this.Hide();	
			*/		
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
			 MainForm menu = new MainForm(); 
		     menu.Show();
		     this.Close();
		}
	}
}
