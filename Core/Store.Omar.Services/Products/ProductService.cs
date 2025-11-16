using AutoMapper;
using Store.Omar.Domain.Cotracts;
using Store.Omar.Domain.Entities.Products;
using Store.Omar.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Services.Products
{
    public class ProductService(IUnitOfWork _unitOfWork , IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<ProductResposnse>> GetAllProductsAsync()
        {
           var products =  await _unitOfWork.GetRepository<int, Product>().GetAllAsync();
           var result =  _mapper.Map<IEnumerable<ProductResposnse>>(products);
            return result;
        }
        public async Task<ProductResposnse> GetProductByIdAsync(int id)
        {
             var product= await _unitOfWork.GetRepository<int, Product>().GetAsync(id);
            var result = _mapper.Map<ProductResposnse>(product);
            return result;

        }
       
        public async Task<IEnumerable<ProductBrandResponse>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<int, ProductBrand>().GetAllAsync();
            var result = _mapper.Map<IEnumerable<ProductBrandResponse>>(brands);
            return result;
        }

        public async Task<IEnumerable<ProductTypeResponse>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<int, ProductType>().GetAllAsync();
            var result = _mapper.Map<IEnumerable<ProductTypeResponse>>(types);
            return result;
        }

      
    }
}
