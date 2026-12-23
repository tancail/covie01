using System.Collections.Generic;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class TinhTrangBLL
    {
        private readonly TinhTrangDAL dal =
            new TinhTrangDAL();

        public List<TinhTrang> GetAll()
        {
            return dal.GetAll();
        }
    }
}