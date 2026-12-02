using System;

namespace Talabat.Dtos
{
    public class ProductToReturnDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? PictureUrl { get; set; }
        public int CategoryId { get; set; } // Foreign key to the ProductCategory entity
        public string? ProductCategory { get; set; } // Navigation property to the ProductCategory entity
        public int BrandId { get; set; } // Foreign key to the ProductBrand entity
        public string? ProductBrand { get; set; } // Navigation property to the ProductBrand entity

    }
}
