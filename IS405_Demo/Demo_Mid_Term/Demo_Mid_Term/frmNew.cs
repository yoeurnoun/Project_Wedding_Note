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
    public partial class frmNew : Form
    {
        public frmNew()
        {
            InitializeComponent();
        }
        public frmNew(frmMain fr) {
            frm = fr;
            InitializeComponent();
        }
        frmMain frm = new frmMain();

        private void frmNew_Load(object sender, EventArgs e)
        {
            List<ClsProjectType> lsP = new List<ClsProjectType> ();
            ClsProjectType obj;
            obj = new ClsProjectType();
            obj.code = "001";
            obj.name = "អាពាហ៍ពិពាហ៍";
            lsP.Add (obj);

            obj = new ClsProjectType();
            obj.code = "002";
            obj.name = "ឡើងគេហដ្ឋាន";
            lsP.Add(obj);

            obj = new ClsProjectType();
            obj.code = "003";
            obj.name = "ខួបកំណើត";
            lsP.Add(obj);

            bsType.DataSource = lsP;
        }

        [Obsolete]
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (txtName.Text.ToString() == "")
            {
                MessageBox.Show("Please Input Project Name");
            }
            else { 
                ClsLogin login = new ClsLogin();
                DataTable dt = new DataTable();
                bool find = false;
                if (login._ErrorCode == 0) {

                    string str = "select DocEntry from tbNewProject where ProjectType in(N'" + cboType.SelectedValue + "')  and ProjectName in('" + txtName.Text + "')";
                    login._adapter = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                    login._adapter.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        find = true;
                    }
                    if (find == false)
                    {
                        login._cmd = new System.Data.SqlClient.SqlCommand();
                        login._cmd.Connection = login._con;
                        login._cmd.CommandText = "insert into tbNewProject values(N'" + cboType.SelectedValue + "',N'" + txtName.Text + "')";


                        if (login._cmd.ExecuteNonQuery() == 1)
                        {
                            frm.ProjectType = cboType.SelectedValue.ToString();
                            frm.ProjectName = getDocEntry();
                            frm.btnNew.Enabled = true;
                            frm.txtSearch.Enabled = true;
                            frm.btnReport.Enabled = true;
                            frm.LoadReport();
                            frm.clear();
                            this.Hide();

                        }
                        else
                        {
                            MessageBox.Show("Add Fail");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Project Name Already Created");
                    }
                }
                else
                {
                    MessageBox.Show(login._ErrMsg);
                }
            }
        }
        public string getDocEntry()
        {
            string id = "0";
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();
            if (login._ErrorCode == 0)
            {
                string str = "select DocEntry from tbNewProject where ProjectType in(N'" + cboType.SelectedValue + "')  and ProjectName in('"+txtName.Text+"')";
                login._adapter = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                login._adapter.Fill(dt);
                foreach (DataRow row in dt.Rows) { 
                    id = row[0].ToString();
                }
            }
            else
            {
                MessageBox.Show(login._ErrMsg);
            }
            return id;
        }
    }
}
