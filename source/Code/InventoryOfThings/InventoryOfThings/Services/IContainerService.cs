using System;
using InventoryOfThings.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public interface IContainerService
    {
        /// <summary>
        /// Methode erstellt einen Container und speichert ihn in der Datenbank.
        /// </summary>
        /// <param name="containerToCreate">Container, der erstellt werden soll</param>
        /// <returns></returns>
        Task<bool> CreateContainerAsync(ContainerDto containerToCreate);

        /// <summary>
        /// Methode updatet einen Container und speichert die Änderungen in die Datenbank.
        /// </summary>
        /// <param name="containerWithChanges">Container mit Änderungen</param>
        /// <returns></returns>
        Task<bool> UpdateContainerAsync(ContainerDto containerWithChanges);

        /// <summary>
        /// Methode gibt einen Container auf Basis einer Guid zurück.
        /// </summary>
        /// <param name="containerId">Guid des Containers</param>
        /// <returns></returns>
        Task<ContainerDto> GetContainerByIdAsync(Guid containerId);

        /// <summary>
        /// Methode gibt eine Liste zurück, die alle Container beinhaltet.
        /// </summary>
        /// <returns></returns>
        Task<List<ContainerDto>> GetContainersAsync();

        Task<ContainerDto> GetContainerByQRAsync(Guid qrCode);
    }
}
