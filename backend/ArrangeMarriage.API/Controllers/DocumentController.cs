using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ArrangeMarriage.API.Security;
using ArrangeMarriage.Application.Interfaces;
using ArrangeMarriage.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArrangeMarriage.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;

        public DocumentController(
            IDocumentService documentService,
            IUserService userService,
            INotificationService notificationService)
        {
            _documentService = documentService;
            _userService = userService;
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<IActionResult> UploadDocument([FromBody] Document document)
        {
            if (!User.CanAccessUser(document.UserId)) return Forbid();
            if (string.IsNullOrWhiteSpace(document.DocumentType) || string.IsNullOrWhiteSpace(document.FileUrl))
            {
                return BadRequest("DocumentType and FileUrl are required.");
            }

            try
            {
                return Ok(await _documentService.UploadDocumentAsync(document));
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found.");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserDocuments(Guid userId)
        {
            if (!User.CanAccessUser(userId)) return Forbid();
            return Ok(await _documentService.GetUserDocumentsAsync(userId));
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingDocuments()
        {
            return Ok(await _documentService.GetPendingDocumentsAsync());
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("verify/{documentId}")]
        public async Task<IActionResult> VerifyDocument(Guid documentId)
        {
            var doc = await _documentService.GetDocumentByIdAsync(documentId);
            if (doc == null) return NotFound();

            await _documentService.VerifyDocumentAsync(documentId);

            var owner = await _userService.GetUserByIdAsync(doc.UserId);
            if (owner != null)
            {
                await _notificationService.SendEmailAsync(
                    owner.Email,
                    "Document Verified",
                    $"Your {doc.DocumentType} document has been verified by our team.");
            }

            return Ok("Document verified successfully");
        }
    }
}
