using api.Dtos.Comment;
using api.models;
using api.User.models;
using api.Create.Dtos.Comment;
using CommentModel = api.models.Comment;

namespace api.Mappers
{
    public static class CommentMappers
    {
        public static CommentDto ToCommentDto(this CommentModel commentModel)
        {
            return new CommentDto
            {
                Id = commentModel.Id,
                Title = commentModel.Title,
                Content = commentModel.Content,
                CreatedOn = commentModel.CreatedOn,
                CreatedBy = commentModel.AppUser.UserName,
                StockId = commentModel.StockId
            };
        }

        public static CommentModel ToCommentFromCreateDto(this CreateCommentRequest commentDto, int stockId)
        {
            return new CommentModel
            {
                Title = commentDto.Title,
                Content = commentDto.Content,
                StockId = stockId
            };
        }
    }
}