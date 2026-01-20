using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Domain.DTOs.Responses
{
    public class DefaultResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public int? StatusCode { get; set; }
    }
}
