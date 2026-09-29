using Shop.Domain.CommentAgg;
using Shop.Query.Comments.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Query.Comments;

public static class CommentMapper
{
    public static CommentDto Map (this Comment? comment)
    {
        if (comment == null)
            return null;
        return new CommentDto()
        {
            UserId = comment.UserId,
            CreationDate = comment.CreationDate,
            Id = comment.Id,
            ProductId = comment.ProductId,
            Status = comment.Status,
            Text = comment.Text,
        };
    }
    public static CommentDto MapFilterData(this Comment comment)
    {
        return new CommentDto()
        {
            UserId = comment.UserId,
            CreationDate = comment.CreationDate,
            Id = comment.Id,
            ProductId = comment.ProductId,
            Status = comment.Status,
            Text = comment.Text,
        };
    }
}
