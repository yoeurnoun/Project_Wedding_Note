using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Demo_Mid_Term.Classes;

namespace Demo_Mid_Term
{
    public partial class frmSetup : Form
    {
        public frmSetup()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        
        [Obsolete]
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClsLogin login = new ClsLogin();
            if (login._ErrorCode == 0)
            {
                string str = "insert into tbSetup values(N'" + txtName.Text + "')";
                login._cmd = new System.Data.SqlClient.SqlCommand(str);
                login._cmd.Connection = login._con;
                login._cmd.CommandText = str;
                if (login._cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Add Successfully");
                    loadData();
                }
                else {
                    MessageBox.Show("Add Fail!");
                }
            }else { 
                MessageBox.Show(login._ErrMsg);
            }
        }

        [Obsolete]
        private void frmSetup_Load(object sender, EventArgs e)
        {
            loadData();
        }

        [Obsolete]
        public void loadData() {
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();
            ClsSetup clsSetup;
            List<ClsSetup> clsSetups = new List<ClsSetup>();
            if (login._ErrorCode == 0)
            {
                string str = "select * from tbSetup";
                login._adapter = new System.Data.SqlClient.SqlDataAdapter(str,login._con);
                login._adapter.Fill(dt);
                foreach (DataRow row in dt.Rows) { 
                    clsSetup = new ClsSetup();
                    clsSetup.DocEntry = Convert.ToInt32(row[0].ToString());
                    clsSetup.Name = row[1].ToString();
                    clsSetups.Add(clsSetup);
                }
                dgvShow.DataSource = null;
                bsSetup.DataSource = clsSetups;
                dgvShow.DataSource = bsSetup;
            }
            else
            {
                MessageBox.Show(login._ErrMsg);
            }
        }
    }
}
