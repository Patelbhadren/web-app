using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text;
using web_api.Models;

namespace UI.Controllers
{
    public class ProductController : Controller
    {

            private readonly HttpClient _client;

            public ProductController()
            {
                _client = new HttpClient();
                _client.BaseAddress = new Uri("https://localhost:7269/api/");
            }

        // GET: Product/Index
        //public IActionResult Index()
        //{
        //    List<Product> productList = new List<Product>();
        //    HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "api/grocessary/GetAllProduct/all").Result;

        //    if (response.IsSuccessStatusCode)
        //    {
        //        string data = response.Content.ReadAsStringAsync().Result;
        //        productList = JsonConvert.DeserializeObject<List<Product>>(data);
        //    }


        //    return View(productList);
        //    //return View(_client.li);
        //}
        
        HttpClient client = new HttpClient();

        public ActionResult Index()
        {
            List<Product> products = new List<Product>();
            client.BaseAddress = new Uri("https://localhost:7269/api/Grocessary/GetAllProduct");
            var response = client.GetAsync("Grocessary");
            response.Wait();    
            
            var test = response.Result;
            if(test.IsSuccessStatusCode)
            {
                //var display = test.Content.ReadAsAsync<List<Product>>();
                var display = test.Content.ReadAsAsync<List<Product>>();
                display.Wait();
                products= display.Result;
            }
            return View(products);

        }


        
        [HttpGet]
            public IActionResult Create()
            {
                return View();
            }

            
            [HttpPost]
            public IActionResult Create(Product model)
            {
                try
                {
                    string data = JsonConvert.SerializeObject(model);
                    StringContent content = new StringContent(data, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "Grocessary/AddProduct", content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["successMessage"] = "Product Created.";
                        return RedirectToAction("Index");
                    }
                }
                catch (Exception ex)
                {
                    TempData["errorMessage"] = ex.Message;
                    return View();
                }

                return View();
            }
        
    }
}

