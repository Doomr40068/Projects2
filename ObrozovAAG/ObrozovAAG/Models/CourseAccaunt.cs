using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ObrozovAAG.Models
{
    public class CourseAccaunt
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Text { get; set; }
        public DateTime DateYOU { get; set; }
        public string Creator { get; set; }
        public double Grade { get; set; }
        public string AccauntName { get; set; }
        public string AccauntPassword { get; set; }
        public string AccauntEMail { get; set; }
        public string Avatar { get; set; }
        public string Comments { get; set;}
    }
}
