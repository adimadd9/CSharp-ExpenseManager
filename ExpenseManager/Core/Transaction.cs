using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManager.Core
{
    public class Transaction
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public Transaction() { }
        public Transaction(TransactionType type, decimal amount, DateTime date, string description) 
        {
            Type = type;
            Amount = amount;
            Date = date;
            Description = description;
        }

        public string ToCsvString()
        {
            return $"{Type},{Amount},{Date},{Description}";
        }

        public static Transaction FromCsvString(string line)
        {
            string[] elements = line.Split(',');

            if (elements.Length != 4)
                throw new FormatException("Invalid CSV line");

            return new Transaction
            {
                Type = Enum.Parse<TransactionType>(elements[0]),
                Amount = decimal.Parse(elements[1]),
                Date = DateTime.Parse(elements[2]),
                Description = elements[3]
            };
        }
    }
}
