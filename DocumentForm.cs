using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Lab_21
{
    public partial class DocumentForm : Form
    {
        public string DocTitle = "";

        public DocumentForm()
        {
            InitializeComponent();
        }

        public void LoadFile(string fileName)
        {
            if (fileName.EndsWith(".rtf"))
                richTextBox.LoadFile(fileName);
            else
                richTextBox.Text = File.ReadAllText(fileName);

            DocTitle = fileName;
        }

        public void SaveFile(string fileName)
        {
            if (fileName.EndsWith(".rtf"))
                richTextBox.SaveFile(fileName);
            else
                File.WriteAllText(fileName, richTextBox.Text);

            DocTitle = fileName;
        }

        public void AlignLeft() => richTextBox.SelectionAlignment = HorizontalAlignment.Left;
        public void AlignCenter() => richTextBox.SelectionAlignment = HorizontalAlignment.Center;
        public void AlignRight() => richTextBox.SelectionAlignment = HorizontalAlignment.Right;

        public void ChangeFont(FontDialog dialog)
        {
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox.SelectionFont = dialog.Font;
                richTextBox.SelectionColor = dialog.Color;
            }
        }

        public void InsertImage()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Clipboard.SetImage(Image.FromFile(dlg.FileName));
                richTextBox.Paste();
            }
        }

        // Підсвічування C-подібних ключових слів
        public void HighlightSyntax()
        {
            string[] keywords = { "int", "float", "double", "string", "bool", "if", "else", "for", "while", "return" };
            int selStart = richTextBox.SelectionStart;
            foreach (string key in keywords)
            {
                int start = 0;
                while (start < richTextBox.TextLength)
                {
                    int idx = richTextBox.Find(key, start, RichTextBoxFinds.WholeWord);
                    if (idx != -1)
                    {
                        richTextBox.SelectionStart = idx;
                        richTextBox.SelectionLength = key.Length;
                        richTextBox.SelectionColor = Color.Blue;
                        start = idx + key.Length;
                    }
                    else break;
                }
            }
            richTextBox.SelectionStart = selStart;
            richTextBox.SelectionLength = 0;
            richTextBox.SelectionColor = Color.Black;
        }
    }
}