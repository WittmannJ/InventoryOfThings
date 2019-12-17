using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Domain;
using InventoryOfThings.Services.ProductServices;
using InventoryOfThings.Shared;

namespace InventoryOfThings.Services.ContainerServices
{
    public class ContainerWriteService : GenericContainerService, IContainerWriteService
    {
        public readonly IContainerReadService _containerReadService;
        public readonly IProductReadService _productReadService;

        //Todo: Create a ManageGuidService that keeps track of all the used Guids within the application by storing all in-operation Guids in a database
        public ContainerWriteService(IUnitOfWork uow, IContainerReadService containerReadService, IProductReadService productReadService) : base(uow)
        {
            _containerReadService = containerReadService;
            _productReadService = productReadService;
        }

        public async Task<bool> CreateContainerAsync(ContainerDto containerToCreate)
        {
            if(containerToCreate == null)
            {
                throw new ArgumentNullException("containerToCreate", "containerToCreate cannot be null! Please supply a valid ContainerDto-Instance!");
            }
            var container = await CreateContainerInstanceFromDtoAsync(containerToCreate);

            _containerRepository.CreateContainer(container);            
            var success = await _unitOfWork.CompleteAsync();

            return success > 0;
        }

        /// <summary>
        /// Delete the corresponding container of the container guid. => database operation
        /// Checks for
        ///     - Empty Guid
        ///     - Existence of the container
        ///     - If the Container is a parent container
        ///     - If the Container is empty => no products in the container available
        /// </summary>
        /// <param name="containerToDelete"> Guid of the container which should be deleted. </param>
        /// <returns> True, if the container could be successfully deleted otherwise false </returns>
        public async Task<bool> DeleteContainerAsync(Guid containerToDelete)
        {   
            // Check if the guid is empty
            if (containerToDelete.Equals(Guid.Empty))
            {
                throw new ArgumentException("You must submit a Container GUID that is not empty in order to delete a container in the database");
            }

            // Check the existence of container
            var container = await _containerReadService.GetContainerByIdAsync(containerToDelete);
            if (container == null)
            {
                throw new Exception("Couldn't retrieve the Container for the given GUID. No Existence!");
            }

            // Checks if the given container is a parent container
            if (await _containerReadService.CheckIfContainerIsAParentContainer(containerToDelete))
            {
                throw new Exception("You can't delete this Container because it is a parent container");
            }

            // Checks if the given container is empty => no products in the container
            if (await _containerReadService.GetContainerProductCountAsync(containerToDelete) > 0)
            {
                throw new Exception("You can't delete this Container because it still contains Products");
            }
         
            var containerFromDb = await _containerRepository.GetAsync(containerToDelete);
            _containerRepository.Remove(containerFromDb);
            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }

        public async Task<bool> UpdateContainerAsync(ContainerDto containerWithChanges)
        {
            //check for null-value
            if(containerWithChanges == null)
            {
                throw new ArgumentNullException("containerWithChanges", "You must supply a valid ContainerDto-instance in order to update a container in the database");
            }

            if(containerWithChanges.Id.Equals(Guid.Empty) || containerWithChanges.QR.Equals(Guid.Empty))
            {
                throw new ArgumentException("The provided instance of ContainerDto needs to have non-empty values for the Id and QR-property. The Guid-Value mustn't be Guid.Empty!");
            }

            //check if the guid has changed

            var oldContainer = await _containerReadService.GetContainerByIdAsync(containerWithChanges.Id);

            if(oldContainer == null)
            {
                throw new ArgumentNullException("oldContainer", "The container scheduled for updating could not be retrieved from the database!");
            }

            if (!oldContainer.QR.Equals(containerWithChanges.QR))
            {
                var guidToCheck = (Guid)containerWithChanges.QR;
                //The QR-Code did change so it needs to be checked!
                if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(guidToCheck) || await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(guidToCheck))
                {
                    throw new ArgumentException("The QR-Value for this container is already being used! Please choose another Guid for the QR-property");
                }                
            }

            _containerRepository.UpdateContainer(containerWithChanges);
            var databaseOperationResult = await _unitOfWork.CompleteAsync();

            return databaseOperationResult > 0;
        }

        private async Task<Container> CreateContainerInstanceFromDtoAsync(ContainerDto containerToCreate)
        {
            var guidToCheck = (Guid)containerToCreate.QR;

            //Check if containerToCreate contains a valid Guid for the QR property
            if (guidToCheck.Equals(Guid.Empty))
            {
                throw new ArgumentException("The QR-Value for this container cannot be Empty!");
            }

            //Check if the QR-Code is not already being used by another container
            if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(guidToCheck))
            {
                throw new ArgumentException("The QR-Value for this container is already being used by another container! Please choose another Guid for the QR-property");
            }

            //Check if the QR-Code is not already being used by another product
            if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(guidToCheck))
            {
                throw new ArgumentException("The QR-Value for this container is already being used by another product! Please choose another Guid for the QR-property");
            }

            var container = new Container
            {
                Id = Guid.NewGuid(),
                Name = containerToCreate.Name,
                Description = containerToCreate.Description,
                QR = containerToCreate.QR,
                ShortDescription = containerToCreate.ShortDescription,
                ParentID = containerToCreate.ParentID
            };

            return container;

        }
    }
}
