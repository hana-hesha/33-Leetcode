using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _33_Leetcode
{
    internal class Program
    {
        static int RotatedSearch(int[] arr, int target)
        {
            int low = 0;
            int high = arr.Length - 1;
            int mid = low + (high - low) / 2;
            while (low <= high)
            {
                mid = low + (high - low) / 2;

                if (arr[mid] == target)
                {
                    return mid;
                }
                else if (arr[low] <= arr[mid])
                {
                    if (arr[low] <= target && target < arr[mid])
                    {
                        high = mid - 1;
                    }
                    else
                    {
                        low = mid + 1;
                    }
                }
                else if (arr[mid] < target && target <= arr[high])
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }
            return -1;
        }

        static void Main(string[] args)
        {
            int[] arr = { 4, 5, 6, 7, 0, 1, 2 };
            Console.WriteLine(RotatedSearch(arr, 0));

        }
    }
}
