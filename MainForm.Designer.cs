using System.Windows.Forms;

namespace Lab_21
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MainMenu mainMenu;
        private MenuItem menuFile, menuNew, menuOpen, menuSave, menuSaveAs;
        private MenuItem menuEdit, menuAlign, menuAlignLeft, menuAlignCenter, menuAlignRight, menuFont;
        private MenuItem menuLanguage, menuUA, menuEN;

        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private FontDialog fontDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainMenu = new MainMenu();
            this.menuFile = new MenuItem("File");
            this.menuNew = new MenuItem("New", menuNew_Click);
            this.menuOpen = new MenuItem("Open", menuOpen_Click);
            this.menuSave = new MenuItem("Save", menuSave_Click);
            this.menuSaveAs = new MenuItem("Save As", menuSaveAs_Click);

            this.menuEdit = new MenuItem("Edit");
            this.menuAlign = new MenuItem("Align");
            this.menuAlignLeft = new MenuItem("Left", menuAlignLeft_Click);
            this.menuAlignCenter = new MenuItem("Center", menuAlignCenter_Click);
            this.menuAlignRight = new MenuItem("Right", menuAlignRight_Click);
            this.menuFont = new MenuItem("Font", menuFont_Click);

            this.menuLanguage = new MenuItem("Language");
            this.menuUA = new MenuItem("Українська", menuUA_Click);
            this.menuEN = new MenuItem("English", menuEN_Click);

            this.openFileDialog = new OpenFileDialog();
            this.saveFileDialog = new SaveFileDialog();
            this.fontDialog = new FontDialog();

            // Build menu
            this.menuFile.MenuItems.AddRange(new MenuItem[] { menuNew, menuOpen, menuSave, menuSaveAs });
            this.menuAlign.MenuItems.AddRange(new MenuItem[] { menuAlignLeft, menuAlignCenter, menuAlignRight });
            this.menuEdit.MenuItems.AddRange(new MenuItem[] { menuAlign, menuFont });
            this.menuLanguage.MenuItems.AddRange(new MenuItem[] { menuUA, menuEN });
            this.mainMenu.MenuItems.AddRange(new MenuItem[] { menuFile, menuEdit, menuLanguage });

            this.Menu = this.mainMenu;
            this.IsMdiContainer = true;
            this.Text = "Multi-Document Editor";
            this.WindowState = FormWindowState.Maximized;
        }
    }
}