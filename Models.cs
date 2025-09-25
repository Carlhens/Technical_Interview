using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Transaction
    {
        public string TransactionId { get; set; }
        public DateTime TransactionDate {get; set; }
        public decimal Amount { get; set; }
        public string Currency {  get; set; }

        public Transaction(string transactionId, DateTime transactionDate, decimal amount, string currency)
        {
            TransactionId = transactionId;
            TransactionDate = transactionDate;
            Amount = amount;
            Currency = currency;
        }
    }
    
    public class Rate
    {
        //public DateTime RateDate { get; set; }  
        public string Currency { get; set; }
        public decimal RateToCad { get; set; }

        public Rate(string currency, decimal rateToCad)
        { 
            Currency = currency;
            RateToCad = rateToCad;
        }
    }
}
