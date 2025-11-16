using Store.Omar.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResposnse>> GetAllProductsAsync();
        Task<ProductResposnse> GetProductByIdAsync(int id);

        Task<IEnumerable<ProductBrandResponse>> GetAllBrandsAsync();

        Task<IEnumerable<ProductTypeResponse>> GetAllTypesAsync();


    }
}
