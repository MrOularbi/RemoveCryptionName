using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace RemoveCryptionName
{
    public partial class Home : Form
    {
        String cryptName;

        public Home()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            { 
                cryptName = textBox1.Text;
            }else
            {
                MessageBox.Show("Please enter the crypt name to remove.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    while (true) // loop so user can pick multiple folders
                    {
                        if (fbd.ShowDialog() != DialogResult.OK)
                            break; // user clicked Cancel → stop

                        string folderPath = fbd.SelectedPath;
                        int renamedCount = 0;

                        foreach (string filePath in Directory.GetFiles(folderPath))
                        {
                            string fileName = Path.GetFileName(filePath);

                            // Check if filename ends with ".MomB2IlQV"
                            if (fileName.EndsWith($".{cryptName}", StringComparison.OrdinalIgnoreCase))
                            {
                                string newFileName = fileName.Substring(0, fileName.Length - $".{cryptName}".Length);
                                string newPath = Path.Combine(folderPath, newFileName);

                                try
                                {
                                    File.Move(filePath, newPath);
                                    renamedCount++;
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Error renaming {fileName}: {ex.Message}");
                                }
                            }
                        }

                        MessageBox.Show($"Folder: {folderPath}\nRenamed {renamedCount} file(s).",
                                        "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
        }

    }
}
