using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            // Используя ранее заполненное статическое поле формы авторизации, заполняем эту форму данными
            label2.Text = Form1.Enter_User.First_Name+ " " + Form1.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == Form1.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(Form1.Enter_User.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
