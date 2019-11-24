using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services.ContainerServices
{
    public class GenericContainerService
    {
        protected readonly IContainerRepository _containerRepository;

        protected readonly IUnitOfWork _unitOfWork;

        public GenericContainerService(IUnitOfWork uow)
        {
            _containerRepository = uow.Containers;
            _unitOfWork = uow;
        }
    }
}
