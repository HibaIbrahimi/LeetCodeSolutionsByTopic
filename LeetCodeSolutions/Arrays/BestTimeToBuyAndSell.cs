using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeSolutions.Arrays
{
    public class BestTimeToBuyAndSell
    {
        public static int MaxProfit(int[] prices)
        {
            if (prices == null || prices.Length == 0)
                return 0;

            int MaxProfit = 0;
            int minPrice = prices[0];
            for (int i = 1; i < prices.Length; i++)
            {
               
                int profitToday = prices[i] - minPrice;

                if (profitToday > MaxProfit)
                {
                    MaxProfit = profitToday;
                }
                if (prices[i]<minPrice)
                {
                    minPrice = prices[i];
                }

            }
            return MaxProfit;
        }
    }
}
