using Microsoft.Win32;
using Microsoft.Windows.Themes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Shapes;

namespace Pract_11.Models
{
    class DocumentFacade
    {
        public string GetFolder()
        {
            try
            {
                var dialog = new OpenFolderDialog
                {
                    Title = "Выберите папку",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true)
                {
                    return dialog.FolderName;
                }
                else
                {
                    MessageBox.Show("ошибка чтения папки");
                    return "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ошибка чтения папки");
                return "";
            }
        }

        public List<FileClass> GetList(string folder)
        {
            try
            {
                if (folder == "")
                {
                    MessageBox.Show("Папкa null");
                    return new List<FileClass>();
                }

                var list = new List<FileClass>();

                string[] fullPaths = Directory.GetFiles(folder);

                foreach (string path in fullPaths)
                {
                    FileClass fc = new FileClass();
                    fc.FullPath = path;
                    fc.Name = System.IO.Path.GetFileName(path);
                    if (fc.Name.Contains(".txt") || fc.Name.Contains(".md"))
                        list.Add(fc);
                }

                return list;
            }
            catch
            {
                MessageBox.Show("Ошибка чтения папки");
                return new List<FileClass>();
            }
        } 


        public string ReadDoc(FileClass? fc,string role)
        {
            try
            {
                if (fc == null)
                {
                    MessageBox.Show("Выберите файл");
                    return "";

                }

                if (DocumentAccessProxy.CheckDoc(role, fc.Name))
                {
                    return File.ReadAllText(fc.FullPath);
                }
                else
                {
                    MessageBox.Show("Недостаточно прав");
                    return "";
                }
            }
            catch
            {
                MessageBox.Show("Ошибка чтения файла");
                return "";
            }
        }




    }
}
