using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
namespace DAL.Exceptions
{
    public class DataAccessException : Exception
    {
        public DataAccessException(Exception ex, string customMessage, ILogger logger) : base(customMessage, ex)
        {
            logger.LogError($"main exception {ex.Message} developer custom exception " +
                $"{customMessage}");
        }
    }
}
