using metiers.DTO;
using metiers.Models;
using API_2.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All endpoints require authentication
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentController(IPaymentRepository paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        // ---------------------- CREATE PAYMENT ----------------------
        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Get current user ID
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            // Validate amount
            if (dto.Amount <= 0)
                return BadRequest("Payment amount must be greater than zero.");

            // Create payment
            var payment = new Payment
            {
                UserId = currentUserId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                TransactionId = dto.TransactionId,
                PaymentDetails = dto.PaymentDetails,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            await _paymentRepo.AddAsync(payment);
            await _paymentRepo.SaveChangesAsync();

            // Return DTO
            var result = new PaymentDto
            {
                PaymentId = payment.Id,
                UserId = payment.UserId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            };

            return Ok(result);
        }

        // ---------------------- COMPLETE PAYMENT ----------------------
        [HttpPost("{paymentId}/complete")]
        public async Task<IActionResult> CompletePayment(int paymentId, [FromBody] CompletePaymentRequest? request = null)
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);
            if (payment == null)
                return NotFound("Payment not found.");

            // Users can only complete their own payments unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != payment.UserId && !User.IsInRole("Admin"))
                return Forbid();

            // Update payment status
            payment.Status = "Completed";
            payment.CompletedAt = DateTime.Now;
            if (request != null && !string.IsNullOrEmpty(request.TransactionId))
            {
                payment.TransactionId = request.TransactionId;
            }

            _paymentRepo.Update(payment);
            await _paymentRepo.SaveChangesAsync();

            var result = new PaymentDto
            {
                PaymentId = payment.Id,
                UserId = payment.UserId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            };

            return Ok(result);
        }

        // ---------------------- GET PAYMENT BY ID ----------------------
        [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetPayment(int paymentId)
        {
            var payment = await _paymentRepo.GetPaymentWithOrderAsync(paymentId);
            if (payment == null)
                return NotFound("Payment not found.");

            // Users can only see their own payments unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != payment.UserId && !User.IsInRole("Admin"))
                return Forbid();

            var result = new PaymentDto
            {
                PaymentId = payment.Id,
                UserId = payment.UserId,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                CreatedAt = payment.CreatedAt,
                CompletedAt = payment.CompletedAt
            };

            return Ok(result);
        }

        // ---------------------- GET PAYMENTS BY USER ----------------------
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPaymentsByUser(string userId)
        {
            // Users can only see their own payments unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var payments = await _paymentRepo.GetPaymentsByUserAsync(userId);
            if (payments == null || !payments.Any())
                return Ok(new List<PaymentDto>());

            var result = payments.Select(p => new PaymentDto
            {
                PaymentId = p.Id,
                UserId = p.UserId,
                OrderId = p.OrderId,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status,
                TransactionId = p.TransactionId,
                CreatedAt = p.CreatedAt,
                CompletedAt = p.CompletedAt
            }).ToList();

            return Ok(result);
        }

        // ---------------------- VERIFY PAYMENT STATUS ----------------------
        [HttpGet("{paymentId}/verify")]
        public async Task<IActionResult> VerifyPayment(int paymentId)
        {
            var payment = await _paymentRepo.GetByIdAsync(paymentId);
            if (payment == null)
                return NotFound("Payment not found.");

            // Users can only verify their own payments unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != payment.UserId && !User.IsInRole("Admin"))
                return Forbid();

            return Ok(new
            {
                PaymentId = payment.Id,
                Status = payment.Status,
                IsCompleted = payment.Status == "Completed",
                Amount = payment.Amount
            });
        }

        // ---------------------- GET ALL PAYMENTS (ADMIN ONLY) ----------------------
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentRepo.GetAllAsync();
            if (payments == null || !payments.Any())
                return Ok(new List<PaymentDto>());

            var result = payments
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PaymentDto
                {
                    PaymentId = p.Id,
                    UserId = p.UserId,
                    OrderId = p.OrderId,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status,
                    TransactionId = p.TransactionId,
                    CreatedAt = p.CreatedAt,
                    CompletedAt = p.CompletedAt
                }).ToList();

            return Ok(result);
        }
    }

    public class CompletePaymentRequest
    {
        public string? TransactionId { get; set; }
    }
}

