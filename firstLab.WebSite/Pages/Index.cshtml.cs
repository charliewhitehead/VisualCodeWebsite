using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using firstLab.WebSite.Services;
using firstLab.WebSite.Models;
using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//CW -- added the above block of using calls to connect files to make code function

namespace firstLab.WebSite.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        public JsonFileProductService ProductService { get; }
        //CW -- added a public JsonFileProductServe variable "ProductService"
        public IEnumerable<Product>? Products { get; private set; }
        //CW -- added public var products



        public IndexModel(ILogger<IndexModel> logger,
            JsonFileProductService productService)
        //CW -- added JsonFileProdcutService with a productService variable
        {
            _logger = logger;
            ProductService = productService;
            //CW -- added call to connnect .cshtml.cs and this file
        }

        public void OnGet() => Products = ProductService.GetProducts();
            //CW -- added call to get products since that is the data we are wanting to transfer
 

    }
}
