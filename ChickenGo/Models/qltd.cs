using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChickenGo.Models
{
    class qltd
    {
        private string _mamn;
        private string _tenmn;
        private float _giatien;

        public qltd()
        {
        }

        public qltd(string mamn, string tenmn, float giatien)
        {
            this._mamn = mamn;
            this._tenmn = tenmn;
            this._giatien = giatien;
        }

        public qltd(SqlDataReader rd)
        {
            this._mamn = rd["mamn"].ToString();
            this._tenmn = rd["tenmn"].ToString();
            this._giatien = (int)rd["giatien"];
        }

        public string mamn { get => _mamn; set => _mamn = value; }
        public string tenmn { get => _tenmn; set => _tenmn = value; }
        public float giatien { get => _giatien; set => _giatien = value; }
    }
}
