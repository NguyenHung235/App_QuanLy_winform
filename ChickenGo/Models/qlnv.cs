using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChickenGo.Models
{
    class qlnv
    {
        private string _manhanvien;
        private string _tennv;
        private string _chucvu;
        private string _diachi;
        private int _sdt;
        private int _namsinh;
        public qlnv()
        {
        }

        public qlnv(string manhanvien, string tennv, string chucvu, string diachi, int sdt, int namsinh)
        {
            this._manhanvien = manhanvien;
            this._tennv = tennv;
            this._chucvu = chucvu;
            this._diachi = diachi;
            this._sdt = sdt;
            this._namsinh = namsinh;
        }

        public qlnv(SqlDataReader rd)
        {
            this._manhanvien = rd["manhanvien"].ToString();
            this._tennv = rd["tennv"].ToString();
            this._chucvu = rd["chucvu"].ToString();
            this._diachi = rd["diachi"].ToString();
            this._sdt = (int)rd["sdt"];
            this._namsinh = (int)rd["namsinh"];
        }

        public string manhanvien { get => _manhanvien; set => _manhanvien = value; }
        public string tennv { get => _tennv; set => _tennv = value; }
        public string chucvu { get => _chucvu; set => _chucvu = value; }
        public string diachi { get => _diachi; set => _diachi = value; }
        public int sdt { get => _sdt; set => _sdt = value; }
        public int namsinh { get => _namsinh; set => _namsinh = value; }
    }
}
