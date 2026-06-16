using Microsoft.AspNetCore.Mvc;

namespace BTL_FullStack.Controllers
{
    /// <summary>
    /// Controller quản lý Products (mẫu). Tuân thủ chuẩn API: [ApiController], kế thừa ControllerBase, có route và method attributes.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // In-memory store cho ví dụ (thay bằng DB/service trong thực tế)
        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Sample A", Price = 9.99M },
            new Product { Id = 2, Name = "Sample B", Price = 19.99M }
        };

        /// <summary>
        /// Lấy danh sách tất cả products.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(_products);
        }

        /// <summary>
        /// Lấy product theo Id.
        /// </summary>
        /// <param name="id">Id của product</param>
        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        /// <summary>
        /// Tạo mới một product.
        /// </summary>
        /// <param name="model">Dữ liệu product</param>
        [HttpPost]
        public ActionResult<Product> Create([FromBody] ProductCreateModel model)
        {
            var nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            var product = new Product { Id = nextId, Name = model.Name, Price = model.Price };
            _products.Add(product);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        /// <summary>
        /// Cập nhật product theo Id.
        /// </summary>
        /// <param name="id">Id của product</param>
        /// <param name="model">Dữ liệu cập nhật</param>
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] ProductUpdateModel model)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;

            return NoContent();
        }

        /// <summary>
        /// Xóa product theo Id.
        /// </summary>
        /// <param name="id">Id của product</param>
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            _products.Remove(product);
            return NoContent();
        }
    }

    // Simple models for the example controller. Move to separate files in production.
    public class Product
    {
        /// <summary>Product identifier</summary>
        public int Id { get; set; }

        /// <summary>Product name</summary>
        public string? Name { get; set; }

        /// <summary>Product price</summary>
        public decimal Price { get; set; }
    }

    public class ProductCreateModel
    {
        /// <summary>Product name</summary>
        public string? Name { get; set; }

        /// <summary>Product price</summary>
        public decimal Price { get; set; }
    }

    public class ProductUpdateModel
    {
        /// <summary>Product name</summary>
        public string? Name { get; set; }

        /// <summary>Product price</summary>
        public decimal Price { get; set; }
    }
}