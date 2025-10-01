using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChickenGo.Models
{
    class qlkh
    {
        private string _makh;
        private string _tenkh;
        private string _diachi;

        public qlkh()
        {
        }

        public qlkh(string makh, string tenkh, string diachi)
        {
            this._makh = makh;
            this._tenkh = tenkh;
            this._diachi = diachi;
        }

        public qlkh(SqlDataReader rd)
        {
            this._makh= rd["makh"].ToString();
            this._tenkh = rd["tenkh"].ToString();
            this._diachi = rd["diachi"].ToString();
        }

        public string makh { get => _makh; set => _makh = value; }
        public string tenkh { get => _tenkh; set => _tenkh = value; }
        public string diachi { get => _diachi; set => _diachi = value; }
    }
}
