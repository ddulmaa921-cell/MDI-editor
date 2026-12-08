using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace MDI_editor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            IsMdiContainer = true;
            Text = "MDI Editor";
            WindowState = FormWindowState.Maximized;

            CreateMenu();
        }

        private void CreateMenu()
        {
            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem file = new ToolStripMenuItem("Файл");

            file.DropDownItems.Add("Шинэ файл", null,
                (s, e) => NewFile());

            file.DropDownItems.Add("Нээх", null,
                (s, e) => OpenFile());

            file.DropDownItems.Add("Хадгалах", null,
                (s, e) => SaveFile());

            file.DropDownItems.Add("Гарах", null,
                (s, e) => Close());

            ToolStripMenuItem window =
                new ToolStripMenuItem("Цонх");

            window.DropDownItems.Add("Cascade", null,
                (s, e) => LayoutMdi(MdiLayout.Cascade));

            window.DropDownItems.Add("Tile Horizontal", null,
                (s, e) => LayoutMdi(MdiLayout.TileHorizontal));

            window.DropDownItems.Add("Tile Vertical", null,
                (s, e) => LayoutMdi(MdiLayout.TileVertical));

            menu.Items.Add(file);
            menu.Items.Add(window);

            menu.MdiWindowListItem = window;
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void NewFile()
        {
            DocumentForm child = new DocumentForm();
            child.MdiParent = this;
            child.Show();
        }

        private void OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files|*.txt|All files|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DocumentForm child = new DocumentForm();
                child.MdiParent = this;
                child.FilePath = dialog.FileName;
                child.Editor.Text = File.ReadAllText(dialog.FileName);
                child.Text = Path.GetFileName(dialog.FileName);
                child.IsSaved = true;
                child.Show();
            }
        }

        private void SaveFile()
        {
            if (ActiveMdiChild is DocumentForm child)
            {
                if (string.IsNullOrEmpty(child.FilePath))
                {
                    SaveFileDialog dialog = new SaveFileDialog();
                    dialog.Filter = "Text files|*.txt";

                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    child.FilePath = dialog.FileName;
                }

                File.WriteAllText(child.FilePath, child.Editor.Text);
                child.IsSaved = true;
                MessageBox.Show("Амжилттай хадгаллаа!");
            }
        }
    }

    public class DocumentForm : Form
    {
        public RichTextBox Editor = new RichTextBox();
        public string FilePath = "";
        public bool IsSaved = true;

        public DocumentForm()
        {
            Text = "Шинэ файл";
            Width = 600;
            Height = 400;

            Editor.Dock = DockStyle.Fill;
            Editor.Font = new Font("Arial", 12);

            Controls.Add(Editor);
        }
    }
}