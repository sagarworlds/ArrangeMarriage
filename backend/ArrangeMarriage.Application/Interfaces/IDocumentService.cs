using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ArrangeMarriage.Domain.Entities;

namespace ArrangeMarriage.Application.Interfaces
{
    public interface IDocumentService
    {
        /// <summary>Creates a new unverified document record under a server-generated id.</summary>
        /// <exception cref="KeyNotFoundException">No user with <c>document.UserId</c> exists.</exception>
        Task<Document> UploadDocumentAsync(Document document);

        Task<IEnumerable<Document>> GetUserDocumentsAsync(Guid userId);

        Task<IEnumerable<Document>> GetPendingDocumentsAsync();

        Task<Document?> GetDocumentByIdAsync(Guid documentId);

        Task<bool> VerifyDocumentAsync(Guid documentId);
    }
}
