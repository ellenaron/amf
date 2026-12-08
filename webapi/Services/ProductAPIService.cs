using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using webapi.Models.webapi.Models;

namespace webapi.Services
{
    internal class ProductAPIService : IProductAPIService
    {
        HttpClient httpClient;
        public ProductAPIService(HttpClient httpClient) 
        {
            this.httpClient = httpClient;
        }
        public ProductResponse GetProducts()
        {
            // Lekérdezzük az API végpontot és visszaadjuk a termékeket.
            string relativeUrl = "products";
            string json = httpClient.GetStringAsync(relativeUrl).GetAwaiter().GetResult();

            ProductResponse productResponse = 

            List<Product> products = new List<Product>();
            ProductResponse productResponse = new ProductResponse();
            productResponse.Products = products;
            return productResponse;
        }
    }
}
