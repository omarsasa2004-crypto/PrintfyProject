using AutoMapper;
using ElRehabPrinting.API.Data;
using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.Models;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        private readonly IOrderRepository _orderRepo;
        private readonly IAuditLogService _auditLog;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public PaymentService(IPaymentRepository repo, IOrderRepository orderRepo,
            IAuditLogService auditLog, IMapper mapper, AppDbContext context)
        {
            _repo = repo;
            _orderRepo = orderRepo;
            _auditLog = auditLog;
            _mapper = mapper;
            _context = context;
        }

        public async Task<PaymentResponseDto> GetByIdAsync(int id)
        {
            var payment = await _repo.GetWithDetailsAsync(id)
                ?? throw new KeyNotFoundException($"Payment #{id} not found.");
            return _mapper.Map<PaymentResponseDto>(payment);
        }

        public async Task<PaymentResponseDto?> GetByOrderIdAsync(int orderId)
        {
            var payment = await _repo.GetByOrderIdAsync(orderId);
            return payment is null ? null : _mapper.Map<PaymentResponseDto>(payment);
        }

        public async Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto, int creatorId)
        {
            var orderExists = await _orderRepo.ExistsAsync(o => o.Id == dto.OrderId);
            if (!orderExists)
                throw new KeyNotFoundException($"Order #{dto.OrderId} not found.");

            var duplicate = await _repo.ExistsAsync(p => p.Order_Id == dto.OrderId);
            if (duplicate)
                throw new InvalidOperationException($"A payment already exists for order #{dto.OrderId}.");

            var payment = _mapper.Map<Payment>(dto);
            payment.User_Id = creatorId;
            payment.Payment_Status = "PENDING";
            payment.Created_At = DateTime.UtcNow;

            await _repo.AddAsync(payment);
            await _context.SaveChangesAsync();

            var created = await _repo.GetWithDetailsAsync(payment.Id);
            return _mapper.Map<PaymentResponseDto>(created!);
        }

        public async Task MarkPaidAsync(int paymentId, MarkPaidDto dto, int actorId, string actorRole)
        {
            var payment = await _context.Payments.FindAsync(paymentId)
                ?? throw new KeyNotFoundException($"Payment #{paymentId} not found.");

            if (payment.Payment_Status == "PAID")
                throw new InvalidOperationException("Payment is already marked as PAID.");

            payment.Payment_Status = "PAID";
            payment.Paid_At = DateTime.UtcNow;
            payment.Transaction_Reference = dto.TransactionReference ?? payment.Transaction_Reference;

            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "MARK_PAID", "Payment", paymentId, "PENDING", "PAID");
        }

        public async Task MarkFailedAsync(int paymentId, MarkFailedDto dto, int actorId, string actorRole)
        {
            var payment = await _context.Payments.FindAsync(paymentId)
                ?? throw new KeyNotFoundException($"Payment #{paymentId} not found.");

            if (payment.Payment_Status == "PAID")
                throw new InvalidOperationException("Cannot mark a PAID payment as failed.");

            payment.Payment_Status = "FAILED";
            payment.Failure_Reason = dto.FailureReason;

            await _context.SaveChangesAsync();

            await _auditLog.LogAsync(actorId, actorRole, "MARK_FAILED", "Payment", paymentId, "PENDING", "FAILED");
        }
    }
}
