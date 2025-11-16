using AutoMapper;
using Store.Omar.Domain.Entities.Products;
using Store.Omar.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Store.Omar.Services.Mapping.Products
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {

            CreateMap<Product,ProductResposnse>()
                .ForMember(d=>d.Brand,o=>o.MapFrom(s=>s.Brand.Name))
                .ForMember(d=>d.Type,o=>o.MapFrom(s=>s.Type.Name));

            CreateMap<ProductBrand, ProductBrandResponse>();
            CreateMap<ProductType, ProductTypeResponse>();

        }


    }
}
