using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Mid_Term.Classes
{
    class ClsProjectDetails
    {
        public int DocEntry { get; set; }
        public int RowNo { get; set; }
        public string IDNo { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double Kh {  get; set; }
        public double Usd { get; set; }
        public string Other { get; set; }

        public string ProjectType { get; set; }
        public string ProjectCode { get; set; }
    }
}
