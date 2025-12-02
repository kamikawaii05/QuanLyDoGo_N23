using System; 
using System.Data;
using FurnitureManagement.DAL;
using FurnitureManagement.DTO;

namespace FurnitureManagement.BLL
{
    public class ProductService
    {
        private ProductRepo _repo = new ProductRepo();

        public string addProduct(Products p)
        {
            if (p.SalePrice < p.CostPrice)
                return "The selling price cannot be lower than the cost price!";

            try
            {
                if (_repo.insert(p)) return "Success";
                return "Please try again!";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public DataTable GetProductList()
        {
            return _repo.GetAllProducts();
        }

        public DataTable SearchProduct(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _repo.GetAllProducts();
            }
            return _repo.SearchProducts(keyword);
        }

        public string updateProduct(Products p)
        {
            if (p.SalePrice < p.CostPrice)
                return "The selling price cannot be lower than the cost price!";

            try
            {
                if (_repo.update(p)) return "Success";
                return "Please try again!";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public string deleteProduct(string productID)
        {
            try
            {
                if (string.IsNullOrEmpty(productID))
                    return "Invalid product code!";

                if (_repo.delete(productID)) return "Success";
                return "Please try again!";
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE"))
                {
                    return "This product cannot be deleted because a transaction (Invoice) has occurred.";
                }
                return "Error: " + ex.Message;
            }
        }
    }
}