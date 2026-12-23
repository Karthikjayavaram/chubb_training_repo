using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise10
    {
    }

    public static class StringExtension
    {
        public static int WordCount(this string value)
        {
            return value.Split(" ").Length;
        }
    }
}
