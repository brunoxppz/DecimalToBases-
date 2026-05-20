using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ConvertBases
{
    internal class Decimal
    {

    }

    internal class Convert
    {
        internal string convertBases(int value, int baseNumber)
        {
           //Decimal to Bases

            string chars = "0123456789ABCDEF";

            List<char> myList = new List<char>();
            
            //trat zero condition
            if(value == 0)
            {
                return "0";
            }

            // loop division
            while (value > 0)
            {
                var remain = value % baseNumber;
                myList.Add(chars[remain]);
                value = value / baseNumber;
            }

            myList.Reverse();
            return string.Join("", myList);

        }

        internal double BasesToDecimal(string value, int baseNumber)
        {
            //(Bases to Decimal)
            
            //invert value
            List<char> myList = (value).Reverse().ToList();

            string chars = "0123456789ABCDEF";
            double some = 0;

            for (int i = 0; i < myList.Count; i++)
            {
                var number = chars.IndexOf(myList[i]);
                var outNumber = number * Math.Pow(baseNumber, i); //Multiply value to baseNumber at exponent
                some += outNumber;
            }
            return some;
        }
    }

}
