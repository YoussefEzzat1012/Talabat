using System;
using Talabat.Core.Entity;

namespace Talabat.Core.Specifications.Product_Spec
{
    public class ProductWithBrandAndCategorySpecifications : BaseSpecification<Product>
    {
        public ProductWithBrandAndCategorySpecifications() : base()
        {
           AddInclude();
        }

        public ProductWithBrandAndCategorySpecifications(int id) : base(p => p.Id == id)
        {
            AddInclude();
        }

        public void AddInclude()
        {
           Includes.Add(p => p.ProductBrand);
           Includes.Add(p => p.ProductCategory);
        }

        

    }
}
