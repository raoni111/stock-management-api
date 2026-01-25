using stock_management.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Domain.DTOs.Responses
{
    public class ProductsSalesResponse
    {
        public List<ProductSale> Data { get; set; }
        public int Count { get; set; }
    }
}
