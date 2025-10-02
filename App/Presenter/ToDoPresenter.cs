using ToDoApp.App.EventArg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.App.EventArg;
using ToDoApp.App.Model;
using ToDoApp.App.View;
using ToDoApp.DAL.DAO;
using ToDoApp.DAL.ObjectModel;
using ToDoApp.DAL.Repository;
namespace ToDoApp.App.Presenter
{
    public class ToDoPresenter 
    {

        private readonly IToDoView _view;
        public ToDoPresenter(IToDoView view)
        {
            this._view = view;
            _view.GetAll += new EventHandler<ToDoEventArguments>(GetAll);
            _view.GetAllByID += new EventHandler<ToDoEventArguments>(GetAllByID);
            _view.Insert += new EventHandler<ToDoEventArguments>(Insert);
            _view.Update += new EventHandler<ToDoEventArguments>(Update);
            _view.Delete += new EventHandler<ToDoEventArguments>(Delete);
            _view.DoneButtonUpdate += new EventHandler<ToDoEventArguments>(DoneButtonUpdate);

        }

        private void GetAll(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            var items = toDoItemModel.GetAll();
            e.Items = items.ToList();
        }

        private ToDoItem setObject(int id, string title, string description)
        {
            ToDoItem item = new ToDoItem();
            item.Id = id;
            item.Title = title;
            item.Description = description;
            return item;
        }
        private ToDoItem setObject (string title, string description, bool IsDone )
        {
            ToDoItem item = new ToDoItem();
            item.Title = title;
            item.Description = description;
            item.IsDone = IsDone;
            return item;
        }
        private ToDoItem setObject(int Id, bool IsDone)
        {
            ToDoItem item = new ToDoItem();
            item.Id = Id;
            item.IsDone = IsDone;
            return item;
        }
        private void GetAllByID(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            var items = toDoItemModel.Get(e.Id);
            if (items != null)
            {
                e.Items = new List<ToDoItem> { items };
            }
            else
            {
                e.Items = new List<ToDoItem>(); 
            }
        }

        private void Insert(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            ToDoItem item = setObject( e.Title, e.Description, e.IsDone);
            toDoItemModel.Create(item);
        }

        private void Update(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            ToDoItem item = setObject(e.Id,e.Title, e.Description);
            toDoItemModel.Update(item);
        }

        private void Delete(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            toDoItemModel.Delete(e.Id);
        }

        private void DoneButtonUpdate(object sender, ToDoEventArguments e)
        {
            ToDoItemModel toDoItemModel = new ToDoItemModel();
            ToDoItem item = setObject(e.Id,e.IsDone);
            toDoItemModel.DoneButtonUpdate(item);
        }

    }
}
