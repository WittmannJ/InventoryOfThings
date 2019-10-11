using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryOfThings.Contracts.V1
{
    public class ApiRoutes
    {
        public const string Root = "api";
        public const string Version = "v1";
        public const string Base = Root + "/" + Version;

        public static class Products
        {
            public const string GetAll = Base + "/products";

            public const string Update = Base + "/products/{productId}";

            public const string Delete = Base + "/products/{productId}";

            public const string Get = Base + "/products/{productId}";

            public const string Create = Base + "/products";

            public const string Rent = Base + "/products/rent/{productId}";

            public const string Return = Base + "/products/return/{productId}";

        }
    }
}
