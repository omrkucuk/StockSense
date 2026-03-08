using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Exceptions
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(string entityName, object id) : base($"{entityName} with id '{id}' was not found.", 404)
        {
        }
    }
}
