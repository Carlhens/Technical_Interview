using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Exercice
    {
        
        public List<Rate> Rates { get; set; } 
        public List<Transaction> Transactions { get; set; }
        public Exercice() {            
             SetDummyRates();
             SetDummyTransactions();
        }
   
        private void SetDummyRates ()
            {
                Rates = new List<Rate>
                { 
                    new Rate("USD", 1.4333m),
                    new Rate("EUR", 1.4754m),
                    new Rate("GBP", 1.8646m),
                    new Rate("CHF", 1.7336m),
                };
            }
        private void SetDummyTransactions()
            {

                Transactions = new List<Transaction>
                {
                    new Transaction("T1", new DateTime(2025, 09, 16, 09, 09, 23), 563.90m, "CAD"),
                    new Transaction("T2", new DateTime(2025, 09, 15, 10, 22, 35), 826.11m, "USD"),
                    new Transaction("T3", new DateTime(2025, 09, 16, 06, 47, 09), 412.66m, "USD"),
                    new Transaction("T4", new DateTime(2025, 09, 15, 21, 25, 44), 466.10m, "EUR"),
                    new Transaction("T5", new DateTime(2025, 09, 16, 10, 02, 55), 852.18m, "EUR"),
                    new Transaction("T6", new DateTime(2025, 09, 15, 23, 19, 04), 369.67m, "CHF"),
                    new Transaction("T7", new DateTime(2025, 09, 16, 04, 38, 17), 298.51m, "USD"),
                    new Transaction("T8", new DateTime(2025, 09, 16, 13, 03, 39), 551.83m, "CAD"),
                    new Transaction("T9", new DateTime(2025, 09, 15, 14, 49, 05), 207.80m, "CHF"),
                    new Transaction("T10", new DateTime(2025, 09, 15, 15, 08, 11), 606.03m, "CHF"),
                    new Transaction("T11", new DateTime(2025, 09, 16, 04, 36, 49), 621.21m, "EUR"),
                    new Transaction("T12", new DateTime(2025, 09, 16, 05, 50, 23), 792.34m, "CHF"),
                    new Transaction("T13", new DateTime(2025, 09, 16, 05, 33, 12), 629.99m, "CAD"),
                    new Transaction("T14", new DateTime(2025, 09, 15, 16, 51, 26), 156.20m, "CHF"),
                    new Transaction("T15", new DateTime(2025, 09, 15, 10, 13, 20), 122.17m, "USD"),
                    new Transaction("T16", new DateTime(2025, 09, 15, 19, 46, 46), 514.93m, "EUR"),
                    new Transaction("T17", new DateTime(2025, 09, 15, 21, 46, 09), 521.88m, "USD"),
                    new Transaction("T18", new DateTime(2025, 09, 16, 13, 50, 51), 166.00m, "CHF"),
                    new Transaction("T19", new DateTime(2025, 09, 15, 12, 48, 17), 61.53m, "EUR"),
                    new Transaction("T20", new DateTime(2025, 09, 16, 06, 13, 32), 953.01m, "CHF"),
                    new Transaction("T21", new DateTime(2025, 09, 15, 18, 16, 35), 529.17m, "USD"),
                    new Transaction("T22", new DateTime(2025, 09, 16, 07, 58, 04), 512.61m, "CAD"),
                    new Transaction("T23", new DateTime(2025, 09, 15, 22, 52, 43), 202.67m, "CAD"),
                    new Transaction("T24", new DateTime(2025, 09, 15, 07, 53, 13), 46.18m, "EUR"),
                    new Transaction("T25", new DateTime(2025, 09, 16, 16, 18, 10), 828.35m, "EUR"),
                    new Transaction("T26", new DateTime(2025, 09, 16, 02, 41, 06), 437.36m, "CAD"),
                    new Transaction("T27", new DateTime(2025, 09, 15, 15, 46, 24), 713.23m, "USD"),
                    new Transaction("T28", new DateTime(2025, 09, 15, 16, 00, 57), 299.52m, "CHF"),
                    new Transaction("T29", new DateTime(2025, 09, 15, 21, 44, 59), 658.14m, "EUR"),
                    new Transaction("T30", new DateTime(2025, 09, 16, 14, 50, 14), 501.18m, "CHF"),
                    new Transaction("T31", new DateTime(2025, 09, 15, 13, 29, 40), 875.15m, "USD"),
                    new Transaction("T32", new DateTime(2025, 09, 16, 00, 58, 37), 889.99m, "CAD"),
                    new Transaction("T33", new DateTime(2025, 09, 15, 08, 44, 30), 568.70m, "CAD"),
                    new Transaction("T34", new DateTime(2025, 09, 16, 09, 22, 34), 980.70m, "CAD"),
                    new Transaction("T35", new DateTime(2025, 09, 15, 21, 01, 48), 632.32m, "CHF"),
                    new Transaction("T36", new DateTime(2025, 09, 15, 08, 00, 35), 397.08m, "CAD"),
                    new Transaction("T37", new DateTime(2025, 09, 16, 10, 44, 40), 574.55m, "EUR"),
                    new Transaction("T38", new DateTime(2025, 09, 15, 11, 18, 08), 94.56m, "EUR"),
                    new Transaction("T39", new DateTime(2025, 09, 16, 15, 24, 41), 798.13m, "USD"),
                    new Transaction("T40", new DateTime(2025, 09, 16, 01, 59, 37), 784.04m, "CHF"),
                    new Transaction("T41", new DateTime(2025, 09, 16, 00, 43, 14), 591.40m, "CHF"),
                    new Transaction("T42", new DateTime(2025, 09, 15, 23, 25, 34), 671.13m, "CHF"),
                    new Transaction("T43", new DateTime(2025, 09, 16, 06, 43, 30), 313.14m, "EUR"),
                    new Transaction("T44", new DateTime(2025, 09, 15, 16, 52, 41), 399.91m, "CAD"),
                    new Transaction("T45", new DateTime(2025, 09, 15, 22, 23, 22), 568.94m, "CAD"),
                    new Transaction("T46", new DateTime(2025, 09, 16, 08, 17, 29), 508.87m, "USD"),
                    new Transaction("T47", new DateTime(2025, 09, 15, 12, 40, 54), 668.18m, "CHF"),
                    new Transaction("T48", new DateTime(2025, 09, 16, 00, 23, 59), 369.75m, "EUR"),
                    new Transaction("T49", new DateTime(2025, 09, 16, 05, 13, 02), 746.92m, "EUR"),
                    new Transaction("T50", new DateTime(2025, 09, 15, 12, 01, 56), 707.00m, "USD")
                };
            }
  
        public  decimal GetTotalAmountInCad(DateTime startDate, DateTime endDate)
        {
            return 0;
        }

    }
}
