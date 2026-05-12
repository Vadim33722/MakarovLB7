using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using MakarovLB7.NewFolder1;
using System.Reflection;

namespace MakarovLB7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Model1 db = new Model1();

        void StartLoadData()
        {
            db.Users.Load();
            usersBindingSource.DataSource = db.Users.Local.ToBindingList();
            db.Roles.Load();
            rolesBindingSource.DataSource = db.Roles.Local.ToBindingList();
        }

        void SaveData()
        {
            db.SaveChanges();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }


        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usersBindingSource.EndEdit();
            SaveData();
        }


        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }


        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            role_NameComboBox.SelectedIndex = 0;
        }
    }
}