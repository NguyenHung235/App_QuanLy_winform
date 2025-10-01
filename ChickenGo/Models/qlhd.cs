using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ChickenGo.Models
{
    class qlhd
    {
        private string _mahd;
        private string _ngaylap;
        private string _manhanvien;
        private string _mamn;
        private string _makh;
        private string _hoadon;
        private int _tongtien;
        private int _soluong;
        public qlhd()
        {
        }

        public qlhd(string manhanvien,string hoadon, string ngaylap, string mahd, string makh, string mamn, int tongtien, int soluong)
        {
            this._manhanvien = manhanvien;
            this._hoadon = hoadon;
            this._mahd = mahd;
            this._makh = makh;
            this._mamn = mamn;
            this._ngaylap = ngaylap;
            this._tongtien = tongtien;
            this._soluong = soluong;
        }

        public qlhd(SqlDataReader rd)
        {
            this._manhanvien = rd["manhanvien"].ToString();
            this._hoadon = rd["hoadon"].ToString();
            this._mahd = rd["mahd"].ToString();
            this._makh = rd["makh"].ToString();
            this._mamn = rd["mamn"].ToString();
            this._ngaylap = rd["ngaylap"].ToString();
            this._tongtien = (int)rd["tongtien"];
            this._soluong = (int)rd["soluong"];
        }

        public string mahd { get => _mahd; set => _mahd = value; }
        public string makh { get => _makh; set => _makh = value; }
        public string manhanvien { get => _manhanvien; set => _manhanvien = value; }
        public string mamn { get => _mamn; set => _mamn = value; }
        public string ngaylap { get => _ngaylap; set => _ngaylap = value; }
        public int tongtien { get => _tongtien; set => _tongtien = value; }
        public int soluong { get => _soluong; set => _soluong = value; }
        public string hoadon { get => _hoadon; set => _hoadon = value; }
    }
}
