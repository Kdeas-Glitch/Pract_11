using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Pract_11.Models
{
    public class FileReader:INotifyPropertyChanged
    {

        private string textes { get; set; } = "";
        public string Textes
        {
            get { return textes; }

            set { textes = value;
                OnPropertyChanged();
            }
        }




        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
