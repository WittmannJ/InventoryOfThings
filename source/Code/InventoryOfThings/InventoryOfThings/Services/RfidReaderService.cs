using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Data.Persistence;
using InventoryOfThings.Shared;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public class RfidReaderService : IRfidReaderService
    {
        public RfidReaderService()
        {
            LastReadRfidId = String.Empty;
        }
        public string LastReadRfidId { get; set; }

        public event Action OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        //private readonly IProductRepository _productRepository;

        //public RfidReaderService(IUnitOfWork uow)
        //{
        //    _productRepository = uow.Products;
        //}

        //private readonly AppDbContext appDbContext;

        //public RfidReaderService(AppDbContext appDbContext)
        //{
        //    this.appDbContext = appDbContext;
        //}

        public async Task<bool> AddId(string id)
        {
            //var success = await _productRepository.CreateProduct(new Data.Core.Domain.Product());

            //return success;
            ////await appDbContext.rfidCards.AddAsync(new RfidCard(id));
            ////return await appDbContext.SaveChangesAsync() > 0;
            throw new NotImplementedException();
        }

        public async Task<ProductDto> getFirstProduct()
        {
            ////var product = await _productRepository.Get(Guid.Parse("21a3a668-aafb-4967-8b31-1f796df32190"));
            //var products = await _productRepository.GetAll();
            //var product = products.FirstOrDefault();

            //if(product == null)
            //{
            //    return new ProductDto { Id = Guid.NewGuid() };
            //}

            //var productdto = new ProductDto
            //{
            //    Name = product.Name,
            //    Id = product.Id,
            //    Description = product.Description,
            //    Amount = product.Amount,
            //    IsAvailable = product.IsAvailable,
            //    IsWorking = product.IsWorking,
            //    ShortDescription = product.ShortDescription,
            //    Picture = null,
            //    QR = null

            //};

            //return productdto;
            throw new NotImplementedException();

        }

        public async Task<List<RfidCard>> GetIds()
        {
            //return await appDbContext.rfidCards.ToListAsync();
            throw new NotImplementedException();
        }

        public bool SaveRfidId(string rfidId)
        {
            try
            {
                this.LastReadRfidId = rfidId;
                NotifyStateChanged();
                return true;
            }
            catch
            {
                //Todo: use ILogger to log error
                return false;
            }
        }

        public string getLastScannedRfidId()
        {
            return this.LastReadRfidId;
        }
    }
}
