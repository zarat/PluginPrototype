using PluginInterface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Plugin2Namespace
{


    public class ctlMain : System.Windows.Forms.UserControl
    {
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private System.ComponentModel.Container components = null;
        private Button button1;
        private TextBox textBox1;

        public IPluginHost Host { get; set; }
        public IPlugin PluginContext { get; set; }

        public string query = String.Empty;

        public ctlMain()
        {

            InitializeComponent();

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 483);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(793, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(231, 53);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(37, 56);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 6;
            // 
            // ctlMain
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.statusStrip1);
            this.Name = "ctlMain";
            this.Size = new System.Drawing.Size(793, 505);
            this.Load += new System.EventHandler(this.ctlMain_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void ctlMain_Load(object sender, System.EventArgs e)
        {
            //this.Host.Feedback("Welcome Feedback", this.PluginContext);
            toolStripStatusLabel1.Text = "Erfolgreich gestartet";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*
            IPlugin plugin = Host.GetPlugin("Plugin 1");

            if (plugin is ITextProvider provider)
            {
                textBox1.Text = provider.GetText();
            }
            else
            {
                MessageBox.Show("Plugin 1 ist nicht verfügbar.");
            }
            */

            if (Host.GetPlugin("Plugin 1") is IPlugin1Functions plugin1)
            {
                // Text auslesen
                string text = plugin1.GetText();

                // Text verändern
                plugin1.SetText("Hallo von Plugin 2");

                // Berechnung ausführen
                int ergebnis = plugin1.Addiere(10, 20);

                // Ergebnis anzeigen
                textBox1.Text = ergebnis.ToString();

                // Textfeld in Plugin 1 leeren
                //plugin1.ClearText();
            }
        }
    }

}
