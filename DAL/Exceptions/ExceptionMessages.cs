using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Exceptions
{
    public static class ExceptionMessages
    {
        public static string GetAll<T>() =>
            $"An error occurred while retrieving all {typeof(T).Name} records.";

        public static string GetById<T>(Guid id) =>
            $"An error occurred while retrieving {typeof(T).Name} with ID '{id}'.";

        public static string Add<T>() =>
            $"An error occurred while adding a new {typeof(T).Name}.";

        public static string Update<T>(Guid id) =>
            $"An error occurred while updating {typeof(T).Name} with ID '{id}'.";

        public static string ChangeStatus<T>(Guid id) =>
            $"An error occurred while changing the status of {typeof(T).Name} with ID '{id}'.";

        public static string Delete<T>(Guid id) =>
            $"An error occurred while deleting {typeof(T).Name} with ID '{id}'.";
    }
}
