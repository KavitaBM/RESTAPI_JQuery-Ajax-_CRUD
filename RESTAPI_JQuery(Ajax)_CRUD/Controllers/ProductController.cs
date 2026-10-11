using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RESTAPI_JQuery_Ajax__CRUD.Models;

namespace RESTAPI_JQuery_Ajax__CRUD.Controllers
{
    public class ProductController : ApiController
    {
       ProductContext pd=new ProductContext();
       public List<Product> Get()
        {
            List<Product> products = pd.Products.ToList();
            return products;
        }
        public List<Product> Get(string str)
        {
            List<Product> product= pd.Products.Where(x => x.ProductName.Contains(str)).ToList();
            return product;
        }
        public string Post(Product product)
        {
            pd.Products.Add(product);
            pd.SaveChanges();
            return "Added Successfully";
        }
        public string Put(Product product)
        {
           Product p=pd.Products.Where(x=>x.ProductId==product.ProductId).FirstOrDefault();
           p.ProductName=product.ProductName;
           p.ProductDescription=product.ProductDescription;
           p.ProductQuantity=product.ProductQuantity;
           pd.SaveChanges();
           return "Updated Successfully";
        }
        public string Delete(int id)
        {
            Product p = pd.Products.Where(x => x.ProductId == id).FirstOrDefault();
            pd.Products.Remove(p);
            pd.SaveChanges();
            return "Deleted Successfully";
        }
    }
}
