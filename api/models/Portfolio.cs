using api.User.models;
using api.models;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Portfolios.models
{
    [Table("Portfolios")]
    public class Portfolio
    {
        public string AppUserId { get; set; }
        public int StockId { get; set; }
        public AppUser AppUser { get; set; }
        public Stock Stock { get; set; }


        // public class Post
        // {
        //     public int Id { get; set; }

        //     public List<PostTag> PostTags { get; } = [];
        // }

        // public class Tag
        // {
        //     public int Id { get; set; }

        //     public List<PostTag> PostTags { get; } = [];
        // }

        // public class PostTag
        // {
        //     public int? PostId { get; set; }
        //     public int? TagId { get; set; }
        //     public Post Post { get; set; } = null;
        //     public Tag Tag { get; set; } = null;
        // }
    }
}