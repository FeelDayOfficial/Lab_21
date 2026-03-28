using System.Windows.Forms;

namespace Lab_21
{
    partial class DocumentForm
    {
        private System.ComponentModel.IContainer components = null;
        public RichTextBox richTextBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.richTextBox = new RichTextBox();
            this.richTextBox.Dock = DockStyle.Fill;
            this.Controls.Add(this.richTextBox);
            this.Text = "Document";
            this.ClientSize = new System.Drawing.Size(600, 400);
        }
    }
}