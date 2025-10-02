using ToDoApp.App.EventArg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.App.EventArg;
using ToDoApp.DAL.ObjectModel;
using ToDoApp.App.Presenter;

namespace ToDoApp.App.View
{
    public interface IToDoView
    {
        event EventHandler<ToDoEventArguments> GetAll;
        event EventHandler<ToDoEventArguments> GetAllByID;
        event EventHandler<ToDoEventArguments> Insert;
        event EventHandler<ToDoEventArguments> Update;
        event EventHandler<ToDoEventArguments> Delete;
        event EventHandler<ToDoEventArguments> DoneButtonUpdate;
        void AttachPresenter(ToDoPresenter presenter);
    }

}
