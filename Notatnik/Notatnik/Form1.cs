using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace Notatnik
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null; 
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openDialog.Title = "Otwórz plik tekstowy";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                textBox.Text = File.ReadAllText(openDialog.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFilePath == null)
            {
                SaveAsFile(); // Jeśli nie ma ścieżki, otwórz Save As
            }
            else
            {
                File.WriteAllText(currentFilePath, textBox.Text); // Zapisz do istniejącego pliku
            }
        }

        private void SaveAsFile()
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveDialog.Title = "Zapisz plik tekstowy";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = saveDialog.FileName;
                File.WriteAllText(currentFilePath, textBox.Text);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsFile();
        }
    }
}
