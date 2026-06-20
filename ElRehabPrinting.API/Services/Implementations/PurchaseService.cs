using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.Purchases;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepo;
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public PurchaseService(IPurchaseRepository purchaseRepo,
            IInventoryRepository inventoryRepo, IMapper mapper, AppDbContext context)
        {
            _purchaseRepo = purchaseRepo;
            _inventoryRepo = inventoryRepo;
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<PurchaseResponseDto>> GetAllAsync()
        {
            var purchases = await _purchaseRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<PurchaseResponseDto>>(purchases);
        }

        public async Task<PurchaseResponseDto> GetByIdAsync(int id)
        {
            var purchase = await _purchaseRepo.GetWithDetailsAsync(id)
                ?? throw new KeyNotFoundException($"Purchase #{id} not found.");
            return _mapper.Map<PurchaseResponseDto>(purchase);
        }

        public async Task<PurchaseResponseDto> CreateAsync(CreatePurchaseDto dto, int recorderId)
        {
            // Fetch tracked (not AsNoTracking) so the increment below persists
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(i => i.Id == dto.InventoryItemId)
                ?? throw new KeyNotFoundException($"Inventory item #{dto.InventoryItemId} not found.");

            var purchase = _mapper.Map<Purchase>(dto);
            purchase.Total_Cost = dto.QuantityPurchased * dto.UnitCost;
            purchase.Recorder_By = recorderId;
            purchase.Created_At = DateTime.UtcNow;

            // Increment stock AND record purchase in ONE SaveChangesAsync call
            item.Quantity_In_Stock += dto.QuantityPurchased;
            item.Last_Restocked_At = DateTime.UtcNow;
            item.Updated_At = DateTime.UtcNow;

            await _purchaseRepo.AddAsync(purchase);
            await _context.SaveChangesAsync();

            var created = await _purchaseRepo.GetWithDetailsAsync(purchase.Id);
            return _mapper.Map<PurchaseResponseDto>(created!);
        }
    }

   
}
