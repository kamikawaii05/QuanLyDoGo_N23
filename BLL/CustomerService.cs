using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Windows.Markup;

namespace BLL
{
    public class CustomerService
    {
        private CustomerRepo _cusRepo = new CustomerRepo();
        public string createCus(Customers cus)
        {
            if (string.IsNullOrEmpty(cus.FullName))
                return "Please enter customer name!";

            if (string.IsNullOrEmpty(cus.Phone))
                return "Please enter phonenumber!";
            try
            {
                bool isSuccess = _cusRepo.insert(cus);
                if (isSuccess)
                    return "Success";
                else
                    return "Please try again!";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public string updateCus(Customers cus)
        {
            try
            {
                bool isSuccess = _cusRepo.update(cus);
                if (isSuccess) return "Success";
                else return "Please try again";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        public string delete(string cusid)
        {
            try
            {
                bool isSuccess = _cusRepo.delete(cusid);
                if (isSuccess) return "Success";
                else return "Please try again";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public DataTable getListCus()
        {
            return _cusRepo.getAllCus();
        }

    }
}
