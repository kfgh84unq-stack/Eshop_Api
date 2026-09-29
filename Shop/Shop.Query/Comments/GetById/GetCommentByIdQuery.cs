using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructur.Persistent.EF;
using Shop.Query.Comments.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Comments.GetById
{
    public record GetCommentByIdQuery(long CommentId) : IQuery<CommentDto?>;

    internal class GetCommentByIdQueryHandler : IQueryHandler<GetCommentByIdQuery, CommentDto?>
    {
        private readonly  ShopContext _context;

        public GetCommentByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<CommentDto?> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id == request.CommentId,cancellationToken);
            return comment.Map();
        }
    }
}
