using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace RESTAPI_JQuery_Ajax__CRUD.Models
{
    public class ProductContext:DbContext
    {
        public ProductContext():base("myconn") { }
        public DbSet<Product> Products { get; set; }
    }
}