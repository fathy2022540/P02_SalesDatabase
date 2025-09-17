using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace P02_SalesDatabase.Models
{
    internal class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [MaxLength(100),Unicode()]
        public string Name { get; set; }

        [MaxLength(80), Unicode()]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public List<Sale> Sales { get; set; }
    }
}
