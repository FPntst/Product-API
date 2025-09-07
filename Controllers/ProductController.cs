using ApiRestfull.AppDbContext;
using ApiRestfull.Dtos;
using ApiRestfull.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestfull.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly DataContext _context;

        public ProductController(DataContext context)
        {
            _context = context;
        }


        /// <summary>
        /// Cria um novo registro  no banco de dados
        /// </summary>
        /// <param name="model">Modelo de entrada de dados</param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult CreateProduct(CreateProductModel model)
        {
            if (!ModelState.IsValid) {
                return BadRequest();
            }

            var product = new Product(model.Name, model.Price,model.Description,model.Stock);

            _context.Products.Add(product);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetByid), new { id = product.Id },product);

        }


        /// <summary>
        /// Buscar todos os registros no banco de dados
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _context.Products;
            return Ok(products);

        }

        /// <summary>
        /// Busca um registro por Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public IActionResult GetByid(int id)
        {
            var product = GetByIdEntity(id);

            if (product is null) return NotFound();

            return Ok(product);
        }

        /// <summary>
        /// Atualiza registro do produto
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public IActionResult UpdateProduct(int id , UpdateProductModel model )
        {
            if (id != model.Id) return BadRequest();

            var product = GetByIdEntity(id);

            if(product is null) return NotFound();

            try
            {
                product?.Update(model.Price, model.Stock);

                _context.Products.Update(product ?? new Product());
                _context.SaveChanges();

                return NoContent();
            } catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Deletar produtos
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id) 
        {
            var product = GetByIdEntity(id);

            if(product is null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return NoContent();
        }

        /// <summary>
        /// Deletar todos os produtos
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public IActionResult DeleteBatch()
        {
            var produtos = _context.Products;

            _context.RemoveRange(produtos);
            _context.SaveChanges();

            return NoContent();
        }

        private Product GetByIdEntity(int id)
        {
          return _context.Products.SingleOrDefault(p => p.Id == id);
        }


    }
}
