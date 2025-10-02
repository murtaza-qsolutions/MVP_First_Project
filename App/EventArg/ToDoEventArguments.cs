using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.DAL.ObjectModel;

namespace ToDoApp.App.EventArg
{
    public class ToDoEventArguments : EventArgs
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDone { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<ToDoItem> Items { get; set; }
    }
}
