using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Models
{
    internal class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public DateTime Date { get; set; }
        public int productId { get; set; }
        public Product product { get; set; }
        public int CustomerId { get; set; }
        public Customer customer { get; set; }
        public int StoreId { get; set; }
        public Store store { get; set; }
    }
}
