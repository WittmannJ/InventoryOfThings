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

        
        public async Task<bool> DeleteContainerAsync(Guid containerToDelete)
        {   
            // check auf null
            if (containerToDelete.Equals(Guid.Empty))
            {
                throw new ArgumentNullException("containerToDelete", "You must submit a Container GUID that is not empty in order to delete a container in the database");
            }

            // prüfen ob es den Container wirklich gibt
            // retrieval-versuch des zu löschenden Containers aus der Datenbank 
            var container = await _containerReadService.GetContainerByIdAsync(containerToDelete);
           
            if (container == null)
            {
                throw new ArgumentNullException("containerToDelete", "Couldn't retrieve the Container for the given GUID. No Existence!");
            }

            // prüfen ob der container wirklich leer ist - keine Produkte enthält
            var containerProductCount =  await _containerReadService.GetContainerProductCount(containerToDelete);


            if (containerProductCount > 0)
            {
                throw new Exception("You can't delete this Container because it still contains Products");
            }
            else if (containerProductCount < 1)
            {
                var containerFromDb = await _containerRepository.GetAsync(containerToDelete);
                _containerRepository.Remove(containerFromDb);

                var databaseOperationResult = await _unitOfWork.CompleteAsync();

                return databaseOperationResult > 0;
            }
            else
            {
                throw new Exception("something bad happened. Dunno yet what it is lul");
            }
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
