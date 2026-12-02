

namespace Talabat.Core.Entity
{   
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public int CategoryId { get; set; } // Foreign key to the ProductCategory entity
        public ProductCategory ProductCategory { get; set; } // Navigation property to the ProductCategory entity
        public int BrandId { get; set; } // Foreign key to the ProductBrand entity
        public ProductBrand ProductBrand { get; set; } // Navigation property to the ProductBrand entity
    }
}

