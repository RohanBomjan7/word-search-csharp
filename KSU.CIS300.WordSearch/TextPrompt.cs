using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// text
    /// </summary>
    public partial class TextPrompt : Form
    {
        public TextPrompt()
        {
            InitializeComponent();
        }
        /// <summary>
        /// word
        /// </summary>
        public string Word => textBox.Text.Trim().ToLower();
        /// <summary>
        /// initializeComponent
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox = new TextBox();
            this.okButton = new Button();
            this.SuspendLayout();

            // textBox
            this.textBox.Location = new System.Drawing.Point(12, 12);
            this.textBox.MaxLength = 24;
            this.textBox.Size = new System.Drawing.Size(200, 20);

            // okButton
            this.okButton.DialogResult = DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(137, 38);
            this.okButton.Text = "OK";
            this.okButton.Size = new System.Drawing.Size(75, 23);

            // TextPrompt
            this.ClientSize = new System.Drawing.Size(224, 73);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.textBox);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "TextPrompt";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
       /// <summary>
       /// r
       /// </summary>
        private TextBox textBox;
        /// <summary>
        /// okbutton
        /// </summary>
        private Button okButton;
    }
}

