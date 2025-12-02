using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public static class ProductVariationFactory
    {
        public static IProductVariation CurrentProductVariation { get; private set; }

        public static IEnumerable<IProductVariation> AllProductVariations { get; private set; }

        public static void Init(Assembly targetAssembly, Guid productVariationId)
        {
            List<IProductVariation> list = new List<IProductVariation>();
            foreach (var type in targetAssembly.GetTypes())
            {
                if (!type.IsInterface && !type.IsAbstract && type.IsPublic &&
                    type.FindInterfaces(new TypeFilter((_interface, o) => _interface == typeof(IProductVariation)), null).Length > 0)
                {
                    var instance = Activator.CreateInstance(type) as IProductVariation;
                    list.Add(instance);
                    if (instance.Id == productVariationId)
                    {
                        CurrentProductVariation = instance;
                    }
                }
            }
            AllProductVariations = list;
        }
    }
}
