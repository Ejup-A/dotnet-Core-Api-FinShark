using api.models;
using api.Interfaces;
using api.Data;
using api.Controllers;
using api.Update.Dtos.Comment;
using api.Comment.Helpers;
using CommentModel = api.models.Comment;

namespace api.Interfaces
{
    public interface ICommentRepository
    {
         Task<List<CommentModel>> GetAllAsync(CommentQueryObject queryObject);

         Task<CommentModel?> GetByIdAsync(int id);

         Task<CommentModel> CreateAsync(CommentModel commentModel);

         Task<CommentModel?> UpdateAsync(UpdateCommentRequest commentRequest, int id);

         Task<CommentModel?> DeleteAsync(int id); 
    }
}