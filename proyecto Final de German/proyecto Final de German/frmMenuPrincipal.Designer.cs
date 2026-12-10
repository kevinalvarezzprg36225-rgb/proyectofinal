/*
 * Created by SharpDevelop.
 * User: CC2_PC13
 * Date: 08/12/2026
 * Time: 08:07 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace proyecto_Final_de_German
{
	partial class frmMenuPrincipal
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuPrincipal));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbGestion = new System.Windows.Forms.ToolStripButton();
			this.tsbAcercaDe = new System.Windows.Forms.ToolStripButton();
			this.tsbCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbGestion,
									this.tsbAcercaDe,
									this.tsbCerrarSesion,
									this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(476, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbGestion
			// 
			this.tsbGestion.ForeColor = System.Drawing.Color.White;
			this.tsbGestion.Image = ((System.Drawing.Image)(resources.GetObject("tsbGestion.Image")));
			this.tsbGestion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbGestion.Name = "tsbGestion";
			this.tsbGestion.Size = new System.Drawing.Size(67, 22);
			this.tsbGestion.Text = "Gestion";
			this.tsbGestion.Click += new System.EventHandler(this.TsbGestionClick);
			// 
			// tsbAcercaDe
			// 
			this.tsbAcercaDe.ForeColor = System.Drawing.Color.White;
			this.tsbAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("tsbAcercaDe.Image")));
			this.tsbAcercaDe.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAcercaDe.Name = "tsbAcercaDe";
			this.tsbAcercaDe.Size = new System.Drawing.Size(77, 22);
			this.tsbAcercaDe.Text = "AcercaDe";
			this.tsbAcercaDe.Click += new System.EventHandler(this.TsbAcercaDeClick);
			// 
			// tsbCerrarSesion
			// 
			this.tsbCerrarSesion.ForeColor = System.Drawing.Color.White;
			this.tsbCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tsbCerrarSesion.Image")));
			this.tsbCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCerrarSesion.Name = "tsbCerrarSesion";
			this.tsbCerrarSesion.Size = new System.Drawing.Size(93, 22);
			this.tsbCerrarSesion.Text = "CerrarSesion";
			this.tsbCerrarSesion.Click += new System.EventHandler(this.TsbCerrarSesionClick);
			// 
			// tsbSalir
			// 
			this.tsbSalir.ForeColor = System.Drawing.Color.White;
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(49, 22);
			this.tsbSalir.Text = "Salir";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// frmMenuPrincipal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(476, 372);
			this.Controls.Add(this.toolStrip1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "frmMenuPrincipal";
			this.Text = "frmMenuPrincipal";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbCerrarSesion;
		private System.Windows.Forms.ToolStripButton tsbAcercaDe;
		private System.Windows.Forms.ToolStripButton tsbGestion;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
