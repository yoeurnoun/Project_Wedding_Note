using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Mid_Term.Classes
{
    class ClsLogin
    {
        private int ErrorCode;
        private string ErrMsg;
        private SqlConnection con;
        private SqlCommand cmd;
        private SqlDataAdapter adapter;

        public int _ErrorCode { get { return ErrorCode; } }
        public string _ErrMsg { get { return ErrMsg; } }
        public SqlConnection _con { get { return con; } set { con = value; } }
        public SqlCommand _cmd { get { return cmd; } set { cmd = value; } }
        public SqlDataAdapter _adapter { get { return adapter; } set { adapter = value; } }

        [Obsolete]
        public ClsLogin() { 
            getConnection();
        }

        [Obsolete]
        string constr = System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"].ToString();

        [Obsolete]
        private void getConnection() {
            try
            {
                _con = new SqlConnection(constr);
                if (_con.State == System.Data.ConnectionState.Closed) _con.Open();
                if (_con.State == System.Data.ConnectionState.Open) ErrorCode = 0;
                else {
                    ErrorCode = 9999;
                    ErrMsg = "login fail";
                }
            }
            catch (Exception ex)
            {
                ErrorCode = ex.HResult;
                ErrMsg = ex.Message;
            }

        }

    }
}
