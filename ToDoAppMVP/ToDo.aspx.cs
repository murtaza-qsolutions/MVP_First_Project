using ToDoApp.App.EventArg;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Web.UI.WebControls;
using ToDoApp.App.EventArg;
using ToDoApp.App.Presenter;
using ToDoApp.App.View;
using ToDoApp.DAL.ObjectModel;

namespace ToDoApp.UI
{
    public partial class ToDo : System.Web.UI.Page, IToDoView
    {
        private ToDoPresenter _presenter;

        //public event EventHandler AddItemClicked;
        //public event EventHandler UpdateItemClicked;
        //public event EventHandler DeleteItemClicked;
        //public event EventHandler PageLoad;
        //public event EventHandler EditItemClicked;
        public event EventHandler<ToDoEventArguments> GetAll;
        public event EventHandler<ToDoEventArguments> GetAllByID;
        public event EventHandler<ToDoEventArguments> Insert;
        public event EventHandler<ToDoEventArguments> Update;
        public event EventHandler<ToDoEventArguments> Delete;
        public event EventHandler<ToDoEventArguments> DoneButtonUpdate;

        public void AttachPresenter(ToDoPresenter presenter)
        {
            //ToDo
            this._presenter = presenter;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _presenter = new ToDoPresenter(this);
            if (!IsPostBack)
            {
                ShowItems();
            }
        }

        // Add new item
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Insert != null)
            {
                ToDoEventArguments args = new ToDoEventArguments
                {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                IsDone = chkNewIsDone.Checked,
                CreatedAt = DateTime.Now

                };
                Insert(this, args);
                    ShowMessage("Item added successfully.");
                    ClearNewItemInputs();
                    ShowAddButton();
                ShowItems();
                chkNewIsDone.Checked = false;
                //GetAll?.Invoke(this, new ToDoEventArguments());


            }
        }

        // Update existing item
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if(Update != null)
            {
                ToDoEventArguments args = new ToDoEventArguments
                {
                    Id = SelectedIdInternal,
                    Title = txtTitle.Text,
                    Description = txtDescription.Text,
                    IsDone = chkNewIsDone.Checked,
                    CreatedAt = DateTime.Now
                };
                Update(this, args);
                ShowMessage("Item updated successfully.");
                ClearNewItemInputs();
                ShowAddButton();
                GetAll?.Invoke(this, new ToDoEventArguments());
                ShowItems();

            }
        }


        // GridView commands (Edit/Delete)
        protected void gvItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idx = Convert.ToInt32(e.CommandArgument);
            SelectedIdInternal = (int)gvItems.DataKeys[idx].Value;

            switch (e.CommandName)
            {
                case "EditItem":

                    GridViewRow row = gvItems.Rows[idx];

                    string title = row.Cells[0].Text;  
                    string description = row.Cells[1].Text; 

                    txtTitle.Text = title;
                    txtDescription.Text = description;


                    btnAdd.Visible = false;
                    btnUpdate.Visible = true;
                    break;

                case "DeleteItem":
                    if (Delete != null)
                    {
                        ToDoEventArguments arg = new ToDoEventArguments
                        {
                            Id = SelectedIdInternal
                        };
                        Delete(this, arg);
                        GetAll?.Invoke(this, new ToDoEventArguments());
                        ShowItems();
                    }
                    break;
            }
        }

        // IToDoView implementation
        //public string NewTitle => txtTitle.Text;
        //public string NewDescription => txtDescription.Text;
        private int SelectedIdInternal
        {
            get => Convert.ToInt32(ViewState["SelectedId"] ?? "0");
            set => ViewState["SelectedId"] = value;
        }

        public int SelectedId => SelectedIdInternal;
        public string NewTitle
        {
            get => txtTitle.Text;
            set => txtTitle.Text = value;
        }

        public string NewDescription
        {
            get => txtDescription.Text;
            set => txtDescription.Text = value;
        }

        public void ShowItems()
        {

            if (GetAll != null)
            {
                ToDoEventArguments args = new ToDoEventArguments();
                GetAll(this, args);
                gvItems.DataSource = args.Items;
                gvItems.DataBind();
            }
        }

        public void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }

        public void ClearNewItemInputs()
        {
            txtTitle.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }

        public void ShowAddButton()
        {
            btnAdd.Visible = true;
            btnUpdate.Visible = false;
        }
        public void ShowUpdateButton()
        {
            btnAdd.Visible = false;
            btnUpdate.Visible = true;
        }
        protected void chkDone_CheckedChanged(object sender, EventArgs e)
        {
            if (DoneButtonUpdate != null)
            {
            CheckBox chk = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chk.NamingContainer;
            int id = Convert.ToInt32(gvItems.DataKeys[row.RowIndex].Value);

                ToDoEventArguments item = new ToDoEventArguments
            {
                Id = id,
                IsDone = chk.Checked
            };

            DoneButtonUpdate(this, item);
                ShowItems();
            }
        }

        //protected void btnAdd_Click1(object sender, EventArgs e)
        //{

        //}
    }
}
