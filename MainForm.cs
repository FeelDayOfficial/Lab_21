using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Lab_21;

namespace Lab_21
{
    public partial class MainForm : Form
    {
        private int docCounter = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void menuNew_Click(object sender, EventArgs e)
        {
            DocumentForm doc = new DocumentForm();
            doc.DocTitle = "Document " + (++docCounter);
            doc.MdiParent = this;
            doc.Text = doc.DocTitle;
            doc.Show();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                DocumentForm doc = new DocumentForm();
                doc.LoadFile(openFileDialog.FileName);
                doc.MdiParent = this;
                doc.DocTitle = openFileDialog.FileName;
                doc.Text = doc.DocTitle;
                doc.Show();
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is DocumentForm doc)
            {
                doc.SaveFile(doc.DocTitle);
            }
        }

        private void menuSaveAs_Click(object sender, EventArgs e)
        {
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (this.ActiveMdiChild is DocumentForm doc)
                    doc.SaveFile(saveFileDialog.FileName);
            }
        }

        private void menuAlignLeft_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is DocumentForm doc)
                doc.AlignLeft();
        }

        private void menuAlignCenter_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is DocumentForm doc)
                doc.AlignCenter();
        }

        private void menuAlignRight_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is DocumentForm doc)
                doc.AlignRight();
        }

        private void menuFont_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is DocumentForm doc)
                doc.ChangeFont(fontDialog);
        }

        private void menuUA_Click(object sender, EventArgs e)
        {
            menuFile.Text = "Файл";
            menuNew.Text = "Новий";
            menuOpen.Text = "Відкрити";
            menuSave.Text = "Зберегти";
            menuSaveAs.Text = "Зберегти як...";
            menuEdit.Text = "Редагування";
            menuAlign.Text = "Вирівняти";
            menuFont.Text = "Шрифт";
            menuLanguage.Text = "Мова";
        }

        private void menuEN_Click(object sender, EventArgs e)
        {
            menuFile.Text = "File";
            menuNew.Text = "New";
            menuOpen.Text = "Open";
            menuSave.Text = "Save";
            menuSaveAs.Text = "Save As...";
            menuEdit.Text = "Edit";
            menuAlign.Text = "Align";
            menuFont.Text = "Font";
            menuLanguage.Text = "Language";
        }
    }
}