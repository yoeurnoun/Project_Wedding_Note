using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Demo_Mid_Term.Classes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Demo_Mid_Term
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        public string ProjectType;
        public string ProjectName;
        public bool update = false;

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //panel1.Visible = false;
            txtAddress.Text = string.Empty;
            txtID.Text = string.Empty;
            cboName.Text = string.Empty;
            NumDollar.Value = 0;
            NumRiels.Value = 0;
            txtOther.Text = string.Empty;
            Enable(false);
            update = false;
            cboName.Items.Clear();
            dgvShow.Rows.Clear();
            frmLogin frm = new frmLogin();
            frm.ShowDialog();
            
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { 
                cboName.Focus();
            }
        }

        private void cboName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtAddress.Focus();
            }
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NumRiels.Focus();
            }
        }

        private void NumRiels_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NumDollar.Focus();
            }
        }

        private void NumDollar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtOther.Focus();
            }
        }

        private void MenuNew_Click(object sender, EventArgs e)
        {
            frmNew frm = new frmNew(this);
            frm.ShowDialog();
        }

        private void MenuOpen_Click(object sender, EventArgs e)
        {
            frmOpen frm = new frmOpen(this);
            frm.ShowDialog();
        }

        private void MenuSetPass_Click(object sender, EventArgs e)
        {
            frmSetPassword frm = new frmSetPassword();
            frm.ShowDialog();
        }

        private void MenuSetup_Click(object sender, EventArgs e)
        {
            frmSetup frm = new frmSetup();
            frm.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            Enable(false);
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();
            if (login._ErrorCode == 0)
            {
                string query = "select * from tbLogin";
                login._adapter = new System.Data.SqlClient.SqlDataAdapter(query,login._con);
                login._adapter.Fill(dt);

                foreach (DataRow row in dt.Rows) {
                    if (row[1].ToString() != null || row[1].ToString() != string.Empty)
                    {
                        frmLogin frmLogin = new frmLogin(this);
                        frmLogin.ShowDialog();
                    }
                }
            }
            else {
                MessageBox.Show(login._ErrMsg);
            }
        }
        public void Enable(Boolean t) {
            txtID.Enabled = t;
            cboName.Enabled = t;
            txtAddress.Enabled = t;
            NumRiels.Enabled = t;
            NumDollar.Enabled = t;
            txtOther.Enabled = t;
            txtSearch.Enabled = t;

            btnNew.Enabled = t;
            btnReport.Enabled = t;
            btnSave.Enabled = t;
            btnUpdata.Enabled = t;
            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            clear();
            Enable(true);
            btnNew.Enabled = false;
            btnUpdata .Enabled = false;
            LoadCboData();
            txtID.Focus();
            dgvShow.ClearSelection();
            dgvShow.Enabled = true;
        }

        [Obsolete]
        public void LoadCboData()
        {
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();

            if (login._ErrorCode == 0)
            {
                string str = "select * from tbSetup";
                login._adapter = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                login._adapter.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                   cboName.Items.Add(row[1].ToString());
                }
            }
            else
            {
                MessageBox.Show(login._ErrMsg);
            }
        }

        [Obsolete]
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Please Input ID No!");
                txtID.Focus();
            }
            else if (cboName.Text == "")
            {
                MessageBox.Show("Please Input Name!");
                cboName.Focus();
            }

            else if (txtAddress.Text == "")
            {
                MessageBox.Show("Please Input Address!");
                txtAddress.Focus();
            }
            else
            {
                ClsLogin login = new ClsLogin();
                if (login._ErrorCode == 0)
                {
                    if (update == false)
                    {
                        string str = "insert into tbProject values(N'" + txtID.Text + "',N'" + cboName.Text + "',N'" + txtAddress.Text + "'," + NumRiels.Value + "," + NumDollar.Value + ",N'" + txtOther.Text + "',N'" + ProjectType + "',N'" + ProjectName + "')";
                        login._cmd = new System.Data.SqlClient.SqlCommand(str);
                        login._cmd.Connection = login._con;
                        login._cmd.CommandText = str;
                        if (login._cmd.ExecuteNonQuery() == 1)
                        {
                            MessageBox.Show("Add Successfully");
                            LoadReport();
                            clear();
                        }
                        else
                        {
                            MessageBox.Show("Add Fail!");
                        }
                    }
                    else {
                        string str = "update tbProject set IDNo = N'" + txtID.Text + "',Name = N'" + cboName.Text + "',Address = N'" + txtAddress.Text + "',KH=" + NumRiels.Value + ",USD=" + NumDollar.Value + ",Other = N'" + txtOther.Text + "' where DocEntry in('"+dgvShow.Rows[dgvShow.CurrentRow.Index].Cells[0].Value.ToString()+"')";
                        login._cmd = new System.Data.SqlClient.SqlCommand(str);
                        login._cmd.Connection = login._con;
                        login._cmd.CommandText = str;
                        if (login._cmd.ExecuteNonQuery() == 1)
                        {
                            MessageBox.Show("Updated Successfully");
                            LoadReport();
                            clear();
                        }
                        else
                        {
                            MessageBox.Show("Updated Fail!");
                        }
                    }
                    
                }
                else
                {
                    MessageBox.Show(login._ErrMsg);
                }
            }
        }

        [Obsolete]
        public void LoadReport()
        {
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();
            List<ClsProjectDetails> ls = new List<ClsProjectDetails>();
            ClsProjectDetails obj;

            if (login._ErrorCode == 0)
            {
                string str = "select * from tbProject where ProjectType in('"+ProjectType+"') and ProjectCode in('"+ProjectName+"') ";
                login._adapter = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                login._adapter.Fill(dt);
                int i = 1;
                foreach (DataRow row in dt.Rows)
                {
                    obj  = new ClsProjectDetails();
                    obj.RowNo = i;
                    obj.DocEntry = Convert.ToInt32(row[0].ToString());
                    obj.IDNo = row[1].ToString();
                    obj.Name = row[2].ToString();
                    obj.Address = row[3].ToString();
                    obj.Kh = Convert.ToDouble( row[4].ToString() );
                    obj.Usd = Convert.ToDouble( row[5].ToString() );
                    obj.Other = row[6].ToString();
                    i = i + 1;
                    ls.Add(obj);
                }
                dgvShow.DataSource = null;
                bsProjectDetail.DataSource = ls;
                dgvShow.DataSource = bsProjectDetail;
                dgvShow.ClearSelection();
                dgvShow.Enabled = true;

            }
            else
            {
                MessageBox.Show(login._ErrMsg);
            }
        }
        public void clear()
        {
            txtAddress.Text = string.Empty;
            txtID.Text = string.Empty;
            cboName.Text = string.Empty;
            NumDollar.Value = 0;
            NumRiels.Value = 0;
            txtOther.Text = string.Empty;
            Enable(false);
            txtSearch.Enabled = true;
            btnReport.Enabled = true;
            btnNew.Enabled = true;
            update = false;
            cboName.Items.Clear();

        }

        private void dgvShow_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if(index > -1)
            {
                txtID.Text = dgvShow.Rows[index].Cells[2].Value.ToString();
                cboName.Text = dgvShow.Rows[index].Cells[3].Value.ToString();
                txtAddress.Text = dgvShow.Rows[index].Cells[4].Value.ToString();
                NumRiels.Value = Convert.ToInt32(dgvShow.Rows[index].Cells[5].Value.ToString());
                NumDollar.Value = Convert.ToInt32(dgvShow.Rows[index].Cells[6].Value.ToString());
                txtOther.Text = dgvShow.Rows[index].Cells[7].Value.ToString();
                Enable(false);
                btnUpdata.Enabled = true;
                btnSave.Enabled = false;
                btnNew.Enabled = true;
                btnReport.Enabled=true;
            }
        }

        private void btnUpdata_Click(object sender, EventArgs e)
        {
            update = true;
            dgvShow.Enabled = false;
            Enable(true);
            txtSearch.Enabled = false;
            btnUpdata.Enabled = false;
            txtID.Focus();

        }

        [Obsolete]
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ClsLogin login = new ClsLogin();
            DataTable dt = new DataTable();
            List<ClsProjectDetails> ls = new List<ClsProjectDetails>();
            ClsProjectDetails obj;
            int i = 1;
            if (login._ErrorCode == 0)
            {
                string str = "";
                if (txtSearch.Text != string.Empty) {
                    if (radioID.Checked)
                    {
                        if (!txtSearch.Text.All(c => Char.IsNumber(c)))
                        {
                            MessageBox.Show("Please enter only numbers.");
                            txtSearch.Text.Remove(txtSearch.Text.Length - 1);
                            txtSearch.Clear();
                            return;
                        }
                        str = "select * from tbProject where IDNo like ('%" + Convert.ToInt32(txtSearch.Text).ToString() + "%') and ProjectType = '" + ProjectType + "' and ProjectCode = '" + ProjectName + "' ";
                        
                    } 
                    else if (radioName.Checked)
                    {
                        str = "select * from tbProject where Name like (N'%"+ txtSearch.Text + "%') and ProjectType = '" + ProjectType + "' and ProjectCode = '" + ProjectName + "'";
                    }

                    login._adapter = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                    login._adapter.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {  
                        obj = new ClsProjectDetails();
                        obj.RowNo = i;
                        obj.DocEntry = Convert.ToInt32(row[0].ToString());
                        obj.IDNo = row[1].ToString();
                        obj.Name = row[2].ToString();
                        obj.Address = row[3].ToString();
                        obj.Kh = Convert.ToDouble(row[4].ToString());
                        obj.Usd = Convert.ToDouble(row[5].ToString());
                        obj.Other = row[6].ToString();
                        i = i + 1;
                        ls.Add(obj);
                    }
                    dgvShow.DataSource = null;
                    bsProjectDetail.DataSource = ls;
                    dgvShow.DataSource = bsProjectDetail;
                    dgvShow.ClearSelection();
                    dgvShow.Enabled = true;
                }
                else
                {
                    LoadReport();
                }
            }
            else
            {
                MessageBox.Show(login._ErrMsg);
            }
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
