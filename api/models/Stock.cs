using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using api.Portfolios.models;

namespace api.models
{
    [Table("Stocks")]
    public class Stock
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;//default value to avoid nulls

        [Column(TypeName = "decimal(18,2)")]//this is to define precision and scale for decimal type in database
        public decimal Purchase { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LastDiv {get; set;}

        public string Industry {get; set;} = string.Empty;

        public long MarketCap {get; set;}

        public List<Comment> Comments {get; set;} = new List<Comment>();

        public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    }
}