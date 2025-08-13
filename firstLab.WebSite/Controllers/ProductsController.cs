using firstLab.WebSite.Services;
using firstLab.WebSite.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;


//@* Name: Charlie Whitehead *@
//@* Updated: May 15th *@
//@* Lab: Week 5A *@

//Lab 5A -- created Controller folder and ProductsController which is an empty API controller
//Lab 5A filled out the controller class declaration as specified in the video


namespace firstLab.WebSite.Controllers
{
    [ApiController]
    [Route("[controller]")]
    //removed the api/ from in front of it
    public class ProductsController : ControllerBase
    {
        public ProductsController(JsonFileProductService productService) 
        { 
            this.ProductService = productService;
        }

        public JsonFileProductService ProductService { get; }

        [HttpGet]
        public IEnumerable<Product> Get()
        {
            return ProductService.GetProducts();
        }
        //makes the routing run correctly

        //[HttpPatch] "[FromBody]"
        [Route("Rate")]
        [HttpGet]
        public ActionResult Get(
            [FromQuery] string ProductId, 
            [FromQuery] int Rating)
        {
            ProductService.AddRating(ProductId, Rating);
            return Ok();
        }
        //5B added actionresult get to allow us to fetch product ratings properly

    }
}
