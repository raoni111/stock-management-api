using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Domain.DTOs.Request
{
    public class ReadProductDTO
    {
        public string? Query { get; set; }

        public int Skip { get; set; } = 0;
        public int Limit { get; set; } = 10;
    }
}
