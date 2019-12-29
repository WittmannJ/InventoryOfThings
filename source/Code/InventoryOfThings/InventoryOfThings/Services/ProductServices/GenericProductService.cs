using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;

namespace InventoryOfThings.Services.ProductServices
{
    public class GenericProductService
    {
        protected readonly IProductRepository _productRepository;
        protected readonly IContainerRepository _containerRepository;


        protected readonly IUnitOfWork _unitOfWork;

        public GenericProductService(IUnitOfWork uow, IContainerRepository containerRepository, IProductRepository productRepository)
        {
            _productRepository = productRepository;
            _unitOfWork = uow;
            _containerRepository = containerRepository;
        }
    }
}
