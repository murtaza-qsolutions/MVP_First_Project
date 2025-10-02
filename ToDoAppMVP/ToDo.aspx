<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ToDo.aspx.cs" Inherits="ToDoApp.UI.ToDo" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>ToDo - MVP Example</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!-- Message label -->
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

            <!-- Input fields for new ToDo item -->
            <div>
                <asp:TextBox ID="txtTitle" runat="server" Placeholder="Title" />
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Placeholder="Description" />
                <asp:CheckBox ID="chkNewIsDone" runat="server" Text="Mark as Done?" />

                <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" Visible="false" />
            </div>

            <!-- GridView for ToDo items -->
            <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" DataKeyNames="Id" 
                OnRowCommand="gvItems_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:TemplateField HeaderText="Done">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkDone" runat="server"
                                Checked='<%# Bind("IsDone") %>'
                                AutoPostBack="true"
                                OnCheckedChanged="chkDone_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="EditItem" Text="Edit" ButtonType="Button" />
                    <asp:ButtonField CommandName="DeleteItem" Text="Delete" ButtonType="Button" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
