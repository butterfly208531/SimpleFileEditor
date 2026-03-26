using System;
using System.IO;
using System.Windows.Forms;

namespace SimpleFileEditor
{
    public partial class MainForm : Form
    {
        private string currentFilePath = null;
        private bool isModified = false;

        public MainForm()
        {
            InitializeComponent();
            UpdateTitle();
            SetStatus("Ready");
            richTextBox.TextChanged += richTextBox_TextChanged;
            richTextBox.SelectionChanged += richTextBox_SelectionChanged;
        }

        private void UpdateTitle()
        {
            string name = currentFilePath != null ? Path.GetFileName(currentFilePath) : "Untitled";
            Text = (isModified ? "* " : "") + name + " — Simple File Editor";
        }

        private void SetStatus(string message)
        {
            statusLabel.Text = message;
            fileInfoLabel.Text = currentFilePath ?? "No file open";
        }

        private bool PromptSaveIfModified()
        {
            if (!isModified) return true;
            string name = currentFilePath != null ? Path.GetFileName(currentFilePath) : "Untitled";
            var result = MessageBox.Show(this,
                $"Do you want to save changes to \"{name}\"?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes) return SaveFile();
            if (result == DialogResult.No) { isModified = false; return true; }
            return false;
        }

        private bool SaveFile()
        {
            if (currentFilePath == null) return SaveFileAs();
            try
            {
                File.WriteAllText(currentFilePath, richTextBox.Text);
                isModified = false;
                UpdateTitle();
                SetStatus("Saved: " + currentFilePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save file:\n" + ex.Message, "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool SaveFileAs()
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                dlg.DefaultExt = "txt";
                dlg.Title = "Save As";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                dlg.FileName = currentFilePath != null ? Path.GetFileName(currentFilePath) : "Untitled.txt";
                if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                currentFilePath = dlg.FileName;
                return SaveFile();
            }
        }

        private void menuNew_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfModified()) return;
            richTextBox.TextChanged -= richTextBox_TextChanged;
            richTextBox.Clear();
            richTextBox.TextChanged += richTextBox_TextChanged;
            currentFilePath = null;
            isModified = false;
            UpdateTitle();
            SetStatus("New file");
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfModified()) return;
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                dlg.Title = "Open File";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    richTextBox.TextChanged -= richTextBox_TextChanged;
                    richTextBox.Text = File.ReadAllText(dlg.FileName);
                    richTextBox.TextChanged += richTextBox_TextChanged;
                    currentFilePath = dlg.FileName;
                    isModified = false;
                    UpdateTitle();
                    SetStatus("Opened: " + currentFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Could not open file:\n" + ex.Message, "Open Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuSave_Click(object sender, EventArgs e)   => SaveFile();
        private void menuSaveAs_Click(object sender, EventArgs e) => SaveFileAs();
        private void menuExit_Click(object sender, EventArgs e)   => Close();

        private void menuUndo_Click(object sender, EventArgs e)      { if (richTextBox.CanUndo) richTextBox.Undo(); }
        private void menuRedo_Click(object sender, EventArgs e)      { if (richTextBox.CanRedo) richTextBox.Redo(); }
        private void menuCut_Click(object sender, EventArgs e)       => richTextBox.Cut();
        private void menuCopy_Click(object sender, EventArgs e)      => richTextBox.Copy();
        private void menuPaste_Click(object sender, EventArgs e)     => richTextBox.Paste();
        private void menuSelectAll_Click(object sender, EventArgs e) => richTextBox.SelectAll();

        private void menuWordWrap_Click(object sender, EventArgs e)
        {
            richTextBox.WordWrap = !richTextBox.WordWrap;
            menuWordWrap.Checked = richTextBox.WordWrap;
        }

        private void menuFont_Click(object sender, EventArgs e)
        {
            using (var dlg = new FontDialog())
            {
                dlg.Font = richTextBox.Font;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    richTextBox.Font = dlg.Font;
            }
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Simple File Editor\nVersion 1.0\n\nBuilt with C# Windows Forms.",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNew_Click(object sender, EventArgs e)   => menuNew_Click(sender, e);
        private void btnOpen_Click(object sender, EventArgs e)  => menuOpen_Click(sender, e);
        private void btnSave_Click(object sender, EventArgs e)  => menuSave_Click(sender, e);
        private void btnCut_Click(object sender, EventArgs e)   => menuCut_Click(sender, e);
        private void btnCopy_Click(object sender, EventArgs e)  => menuCopy_Click(sender, e);
        private void btnPaste_Click(object sender, EventArgs e) => menuPaste_Click(sender, e);

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!isModified) { isModified = true; UpdateTitle(); }
            int pos  = richTextBox.SelectionStart;
            int line = richTextBox.GetLineFromCharIndex(pos) + 1;
            int col  = pos - richTextBox.GetFirstCharIndexOfCurrentLine() + 1;
            SetStatus($"Ln {line}, Col {col}");
        }

        private void richTextBox_SelectionChanged(object sender, EventArgs e)
        {
            int pos  = richTextBox.SelectionStart;
            int line = richTextBox.GetLineFromCharIndex(pos) + 1;
            int col  = pos - richTextBox.GetFirstCharIndexOfCurrentLine() + 1;
            statusLabel.Text = $"Ln {line}, Col {col}";
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!PromptSaveIfModified()) e.Cancel = true;
        }

        private void fileMenu_Click(object sender, EventArgs e) { }
    }
}
