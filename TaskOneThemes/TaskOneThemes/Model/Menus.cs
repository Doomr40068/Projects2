using Avalonia.Controls;
using Avalonia.Media;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskOneThemes.ViewModels;

namespace TaskOneThemes.Model
{
    public class Menus
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageSource { get; set; } = string.Empty;
        public string CommandParameter { get; set; } = string.Empty;
    }
}
