using System;

namespace MyApiProject.Models
{
    public class Bank
    {
        public int Id { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
    }
}