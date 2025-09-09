using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebSocketAverageApp
{
    public class Currency
    {
        public string CurrencyName {  get; set; }
        public double CurrencyPrice {  get; set; }

        public Currency(string currencyName, double currencyPrice)
        {
            this.CurrencyName = currencyName;
            this.CurrencyPrice = currencyPrice;
        }

    }
}
