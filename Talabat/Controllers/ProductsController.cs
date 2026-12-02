using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entity;
using Talabat.Core.Repositories.Contract;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.Product_Spec;
using Talabat.Dtos;
using Talabat.Errors;

namespace Talabat.Controllers
{

    public class ProductsController : BaseApiController
    {
        private readonly IGenericRepository<Product> _productsRepo;

        private readonly IMapper _Mapper;

        public ProductsController(IGenericRepository<Product> productsRepo, IMapper mapper)
        {
            _productsRepo = productsRepo;
            _Mapper = mapper;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetWithSpec(int id)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(id);
            var product = await _productsRepo.GetWithSpec(spec);
            return Ok(_Mapper.Map<Product, ProductToReturnDto>(product));
        }

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductToReturnDto>>> GetProductsWithSpec()
        {
            var spec = new ProductWithBrandAndCategorySpecifications();
            var products = await _productsRepo.GetAllWithSpec(spec);
            return Ok(_Mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDto>>(products));
        }
    }
}
