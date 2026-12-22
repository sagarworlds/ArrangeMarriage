using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArrangeMarriage.Application.Interfaces;
using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Infrastructure.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;

        public DocumentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Document> UploadDocumentAsync(Document document)
        {
            if (!await _context.Users.AnyAsync(u => u.UserId == document.UserId))
            {
                throw new KeyNotFoundException($"User {document.UserId} not found.");
            }

            var created = new Document
            {
                DocumentId = Guid.NewGuid(),
                UserId = document.UserId,
                DocumentType = document.DocumentType.Trim(),
                FileUrl = document.FileUrl.Trim(),
                IsVerified = false,
                VerifiedAt = null,
                UploadedAt = DateTime.UtcNow
            };

            _context.Documents.Add(created);
            await _context.SaveChangesAsync();
            return created;
        }

        public async Task<IEnumerable<Document>> GetUserDocumentsAsync(Guid userId)
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetPendingDocumentsAsync()
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(d => !d.IsVerified)
                .OrderBy(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<Document?> GetDocumentByIdAsync(Guid documentId)
        {
            return await _context.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.DocumentId == documentId);
        }

        public async Task<bool> VerifyDocumentAsync(Guid documentId)
        {
            var doc = await _context.Documents.FindAsync(documentId);
            if (doc == null) return false;

            doc.IsVerified = true;
            doc.VerifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
