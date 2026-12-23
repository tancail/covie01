using System.Collections.Generic;
using System.Linq;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL dal =
            new BenhNhanDAL();

        public List<BenhNhan> GetAll()
        {
            return dal.GetAll();
        }

        public string TinhF(
            BenhNhan bn,
            List<BenhNhan> danhSach)
        {
            int f = 0;
            HashSet<string> daDuyet = new();

            BenhNhan hienTai = bn;

            while (true)
            {
                if (!daDuyet.Add(hienTai.MaBN))
                {
                    return "";
                }

                if (string.IsNullOrWhiteSpace(
                    hienTai.BNTXG))
                {
                    return "F" + f;
                }

                var nguonLay = danhSach.FirstOrDefault(
                    x => x.MaBN == hienTai.BNTXG);

                if (nguonLay == null)
                {
                    return "";
                }

                f++;
                hienTai = nguonLay;
            }
        }

        public List<BenhNhanHienThi> GetDanhSachHienThi()
        {
            var danhSach = dal.GetAll();

            return danhSach.Select(bn =>
                new BenhNhanHienThi
                {
                    MaBN = bn.MaBN,
                    TenBN = bn.TenBN,
                    TenTT = bn.TinhTrang.TenTT,
                    F = TinhF(bn, danhSach)
                }).ToList();
        }

        public string CapNhat(
            string maBN,
            string tenBN,
            int maTT,
            string ghiChu,
            string bntxg)
        {
            maBN = maBN.Trim();
            tenBN = tenBN.Trim();

            if (string.IsNullOrWhiteSpace(maBN) ||
                string.IsNullOrWhiteSpace(tenBN))
            {
                return "Vui lòng nhập đầy đủ thông tin bệnh nhân!";
            }

            if (maBN.Length != 6)
            {
                return "Mã bệnh nhân phải có 6 kí tự!";
            }

            if (tenBN.Length > 150)
            {
                return "Tên bệnh nhân không được vượt quá 150 kí tự!";
            }

            var bn = dal.GetById(maBN);

            if (bn == null)
            {
                bn = new BenhNhan
                {
                    MaBN = maBN,
                    TenBN = tenBN,
                    MaTT = maTT,

                    GhiChu = string.IsNullOrWhiteSpace(ghiChu)
                        ? null : ghiChu,

                    BNTXG = string.IsNullOrWhiteSpace(bntxg)
                        ? null : bntxg
                };

                dal.Insert(bn);
            }
            else
            {
                bn.TenBN = tenBN;
                bn.MaTT = maTT;

                bn.GhiChu = string.IsNullOrWhiteSpace(ghiChu)
                    ? null : ghiChu;

                bn.BNTXG = string.IsNullOrWhiteSpace(bntxg)
                    ? null : bntxg;

                dal.Update(bn);
            }

            return "Cập nhật dữ liệu thành công!";
        }

        public List<BenhNhan> ThongKeTheoTinhTrang(int maTT)
        {
            return dal.GetAll()
                .Where(bn => bn.MaTT == maTT)
                .ToList();
        }
    }

    public class BenhNhanHienThi
    {
        public string MaBN { get; set; } = "";
        public string TenBN { get; set; } = "";
        public string TenTT { get; set; } = "";
        public string F { get; set; } = "";
    }
}