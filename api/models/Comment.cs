using System.ComponentModel.DataAnnotations.Schema;
using api.User.models;

namespace api.models
{
    [Table("Comments")]
    public class Comment
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? StockId { get; set; }//Navigation property to link comment to stock
        public Stock? Stock { get; set; }//how this works is the StockId is the foreign key in the Comment table that references the primary key Id in the Stock table
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}