using System;
using System.IO;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using System.Runtime.InteropServices;

namespace Lab26
{
    public partial class Form1 : Form
    {
        private string templatesPath = Path.Combine(Application.StartupPath, "Templates");

        public Form1()
        {
            InitializeComponent();
            LoadTemplatesList();
        }

        // Завантаження списку доступних шаблонів
        private void LoadTemplatesList()
        {
            if (Directory.Exists(templatesPath))
            {
                string[] files = Directory.GetFiles(templatesPath, "*.dotx");
                foreach (string file in files)
                {
                    cmbTemplates.Items.Add(Path.GetFileNameWithoutExtension(file));
                }
                if (cmbTemplates.Items.Count > 0) cmbTemplates.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Папка Templates не знайдена. Створіть її у bin/Debug.");
            }
        }

        // Відображення прев'ю при зміні вибраного шаблону
        private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedItem == null) return;

            string selectedTemplate = cmbTemplates.SelectedItem.ToString() ?? "";
            string imagePath = Path.Combine(templatesPath, selectedTemplate + ".jpg");

            if (File.Exists(imagePath))
            {
                picPreview.ImageLocation = imagePath;
            }
            else
            {
                picPreview.Image = null;
            }
        }

        // Кнопка генерації та збереження
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedItem == null) return;

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Word Document (*.docx)|*.docx",
                FileName = "Рекламний_Флаєр.docx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string templateName = cmbTemplates.SelectedItem.ToString() ?? "";
                string templateFile = Path.Combine(templatesPath, templateName + ".dotx");
                string savePath = sfd.FileName;

                GenerateDocument(templateFile, savePath);
            }
        }
        
        private void GenerateDocument(string templatePath, string savePath)
        {
            Word.Application? wordApp = null;
            Word.Document? wordDoc = null;

            try
            {
                wordApp = new Word.Application { Visible = false };
                wordDoc = wordApp.Documents.Add(templatePath);

                ReplaceText(wordApp, "[Company]", txtCompany.Text);
                ReplaceText(wordApp, "[Headline]", txtHeadline.Text);
                ReplaceText(wordApp, "[Phone]", txtPhone.Text);
                ReplaceText(wordApp, "[Email]", txtEmail.Text);
                ReplaceText(wordApp, "[Description]", txtDescription.Text);

                wordDoc.SaveAs2(savePath);
                MessageBox.Show("Документ успішно згенеровано та збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка генерації: " + ex.Message);
            }
            finally
            {
                if (wordDoc != null)
                {
                    wordDoc.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
                    Marshal.ReleaseComObject(wordDoc);
                }
                if (wordApp != null)
                {
                    wordApp.Quit();
                    Marshal.ReleaseComObject(wordApp);
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private void ReplaceText(Word.Application app, string findText, string replaceText)
        {
            Word.Find findObject = app.Selection.Find;
            findObject.ClearFormatting();
            findObject.Text = findText;
            findObject.Replacement.ClearFormatting();
            findObject.Replacement.Text = string.IsNullOrEmpty(replaceText) ? " " : replaceText;

            object missing = System.Reflection.Missing.Value;
            object replaceAll = Word.WdReplace.wdReplaceAll;

            findObject.Execute(ref missing, ref missing, ref missing, ref missing, ref missing,
                ref missing, ref missing, ref missing, ref missing, ref missing,
                ref replaceAll, ref missing, ref missing, ref missing, ref missing);
        }
    }
}