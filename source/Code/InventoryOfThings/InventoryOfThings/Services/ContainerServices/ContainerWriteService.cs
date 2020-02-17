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
        
        /// <summary>
        /// Updates the corresponding container in the databse based on the changes in containerWithChanges.
        /// Checked for:
        ///     - Given object is null
        ///     - Id of object is empty
        ///     - QR of object is empty
        ///     - ParentQR of object is empty
        ///     - Queried containerDto from database is null
        ///     - QR-Code has changed
        ///         - QR-Code already assigned to a container
        ///         - QR-Code already assigned to a product
        ///     - ParentQR-Code has changed
        ///         - ParentQR-Code is not assigned to a container
        ///         - ParentQR-Code is already assigned to a product
        /// After the checks we add the corresponding ParentID based on the ParentQR-Code to the given ContainerDTO and make a database update based on this object
        /// </summary>
        /// <param name="containerWithChanges"> ContainerDto-Object with changes </param>
        /// <returns> True, if the update in the database was successful, otherwise false </returns>
        public async Task<bool> UpdateContainerAsync(ContainerDto containerWithChanges)
        {
            //check for null-value
            if (containerWithChanges == null)
            {
                throw new ArgumentNullException("containerWithChanges", "You must supply a valid ContainerDto-instance in order to update a container in the database");
            }

            if (containerWithChanges.Id.Equals(Guid.Empty) 
                || containerWithChanges.QR.Equals(Guid.Empty) 
                || containerWithChanges.QR == null
                || containerWithChanges.ParentQR.Equals(Guid.Empty))
            {
                throw new ArgumentException("The provided instance of ContainerDto needs to have non-empty values for the Id and QR-properties. The Guid-Value mustn't be Guid.Empty!");
            }

            if (containerWithChanges.QR.Equals(containerWithChanges.ParentQR))
            {
                throw new ArgumentException("The QR-Code for the container and the QR-Code for the parent of the container cannot be equals!");
            }

            //Check if the selected parent for new container results in a dependency loop
            if (containerWithChanges.ParentQR != null)
            {
                var parentContainer = await _containerReadService.GetContainerByQRAsync((Guid)containerWithChanges.ParentQR);

                if (parentContainer?.ParentID != null)
                {
                    if (parentContainer.ParentID.Equals(containerWithChanges.Id))
                    {
                        throw new ArgumentException("The creation of this container results in a dependency loop!");
                    }
                }
            }

            // Get ContainerDto from database
            var containerToUpdate = await _containerReadService.GetContainerByIdAsync(containerWithChanges.Id);

            // Check if the containerDTO is null
            if(containerToUpdate == null)
            {
                throw new ArgumentNullException("oldContainer", "The container scheduled for updating could not be retrieved from the database!");
            }

            // Check if the QR Code has changed
            if (!containerToUpdate.QR.Equals(containerWithChanges.QR))
            {
                var guidToCheck = (Guid)containerWithChanges.QR;

                // The QR-Code did change so it needs to be checked!
                // Already assigned to another container?
                if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(guidToCheck))
                {
                    throw new ArgumentException("The QR-Value for this container is already assigned to another container! Please choose another Guid for the QR-property");
                }

                // Already assigned to a product?
                if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(guidToCheck))
                {
                    throw new ArgumentException(
                        "The QR-Value for this container is already assigned to a product! Please choose another Guid for the QR-property");
                }
            }

            // Check if parentQR has changed
            if (!containerToUpdate.ParentQR.Equals(containerWithChanges.ParentQR))
            {
                var parentQRCodeGuidToCheck = (Guid)containerWithChanges.ParentQR;

                // The ParentQR-Code did change so it need to be checked!
                // Check if parentQrCode is assigned to a product
                if (await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAProduct(parentQRCodeGuidToCheck))
                {
                    throw new ArgumentException("The QR-Value for the parent container is already assigned to a product! Please choose another Guid for the QR-property");
                }

                // Check if parentQrCode is really a available container QR-Code
                if (!await _productReadService.CheckIfQRCodeIsAlreadyAssignedToAContainer(parentQRCodeGuidToCheck))
                {
                    throw new ArgumentException("The QR-Value for the parent container is not assigned to a container! Please choose another Guid for the QR-property");
                }
            }
            
            // Check if ParentQR is null
            if (!containerWithChanges.ParentQR.Equals(null))
            {
                // Assign ParentID to containerDTO based on the ParentQR-Code
                containerWithChanges.ParentID = _containerReadService.GetContainerByQRAsync((Guid)containerWithChanges.ParentQR)
                    .Result.Id;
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
