using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Covid19.DAL.Models;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        // Lấy danh sách bệnh nhân
        public List<BenhNhan> GetAll()
        {
            using var db = new Covid19Context();

            return db.BenhNhans
                .Include(bn => bn.TinhTrang)
                .OrderBy(bn => bn.MaBN)
                .ToList();
        }

        // Tìm bệnh nhân theo mã
        public BenhNhan? GetById(string maBN)
        {
            using var db = new Covid19Context();

            return db.BenhNhans.Find(maBN);
        }

        // Thêm mới bệnh nhân
        public void Insert(BenhNhan bn)
        {
            using var db = new Covid19Context();

            db.BenhNhans.Add(bn);
            db.SaveChanges();
        }

        // Cập nhật bệnh nhân
        public void Update(BenhNhan bn)
        {
            using var db = new Covid19Context();

            db.BenhNhans.Update(bn);
            db.SaveChanges();
        }
    }
}