using Demo_Mid_Term.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo_Mid_Term
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public frmLogin(frmMain fr)
        {
            frm =fr;
            InitializeComponent();
        }

        frmMain frm = new frmMain();


        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int found = 0;
                DataTable dt = new DataTable();
                ClsLogin login = new ClsLogin();
                
                if (login._ErrorCode == 0) {
                    string str = "insert into tbLogin values(N'" + txtPassword.Text + "')";
                    login._cmd = new System.Data.SqlClient.SqlCommand(str);
                    login._cmd.Connection = login._con;
                    login._cmd.CommandText = str;
                    string query = "select * from tbLogin where password in(N'"+txtPassword.Text+"')";
                    
                    login._adapter = new System.Data.SqlClient.SqlDataAdapter(query, login._con);
                    login._adapter.Fill(dt);

                    foreach (DataRow row in dt.Rows) {
                        this.Hide();
                        found = 1;
                        frm.panel1.Visible = true;
                    }
                    if ( found == 0 ) {
                        MessageBox.Show("Password Incorrect, Please try again!");
                        txtPassword.Clear();
                    }
                }
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
