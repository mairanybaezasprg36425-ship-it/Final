/*
 * Creado por SharpDevelop.
 * Usuario: elmak
 * Fecha: 08/12/2026
 * Hora: 07:21 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINAL
{
	/// <summary>
	/// Description of Acerca_de.
	/// </summary>
	public partial class Acerca_de : Form
	{
		public Acerca_de()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			MDI M=new MDI();
			M.Show();
			this.Hide();						
		}
	}
}
