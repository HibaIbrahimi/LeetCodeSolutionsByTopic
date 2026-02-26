using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeSolutions.Arrays
{
    public class FirstPractice
    {
        public static int IndiceGrand(int[] nums)
        {
            //EXO 1 Retourner l’indice du plus grand élément.
            if (nums == null || nums.Length == 0)
                return -1;
            int max = 0;
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] > nums[max])
                {
                    max = i;
                }
            }
            return max;
        }
        public static int PositiveCount(int[] arr)
        {
            //EXO 2 Compter combien d’éléments sont strictement positifs.
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                {
                    count++;
                }
            }
            return count;
        }
        //public static void NegativeToFin(int[] arr)
        //{
        //    //EXO 3 Déplacer tous les nombres négatifs à la fin.
        //    int write = 0;
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] >= 0)
        //        {
        //            arr[write] = arr[i];
        //            write++;
        //        }
        //    }
        //}
        // le write pointer , on le fait quand on veux que de ecrire les valeurs , pas swap

        public static void NegativeToFin(int[] arr)
        {
            //EXO 3 Déplacer tous les nombres négatifs à la fin using two pointers
            //var C = new int[] { 1, -1, 0, 3, 5, -1, -2 };
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                if (arr[left] >= 0)
                {
                    left++;
                }
                else if (arr[right] < 0)
                {
                    right--;
                }
                else
                {
                    int temp = arr[left];
                    arr[left] = arr[right];
                    arr[right] = temp;

                    left++;
                    right--;
                }
            }
        }
        public static bool IsStrictCroissant(int[] arr)
        {
            //EXO 4 Vérifier si le tableau est strictement croissant.
            if (arr == null || arr.Length == 0)
                return false;
            for (int i =0; i< arr.Length-1; i++)
            {
                if (arr[i] >= arr[i + 1])
                {
                    return false;
                }                
            }
            return true;
        }

        public static int SecondBig(int[] arr)
        {
            //EXO 5 Trouver le deuxième plus grand élément(sans trier).
            int first = arr.Max();
            int second = int.MinValue;

            for ( int i = 0; i < arr.Length;i++)
            {
                if ( arr[i] > second && second != first )
                {
                    second = arr[i];
                }
            }
            return second;
        }

        //déplacer tous les nombres pairs à gauche et tous les nombres impairs à droite
        public static void PairImprair (int[] arr)
        {
            int left = 0;
            int right = arr.Length-1;

            while (left < right)
            {
                if (arr[left] % 2  == 0)
                {
                    left++;
                }
                else if (arr[right] % 2 != 0)
                {
                    right--;
                }
                else
                {
                    int temp = arr[left];
                    arr[left] = arr[right];
                    arr[right] = temp;
                    left++;
                    right--;
                }
            }
        }
        public static int SecondMax (int[] arr)
        {
            //Trouver le deuxième plus grand élément distinct (sans trier).
            if (arr == null || arr.Length < 2)
                return -1;

            int first = int.MinValue;
            int second = int.MinValue;

            bool foundSecond = false;

            for ( int i = 0; i<arr.Length;i++)
            {
                if (arr[i]> first)
                {
                    int temp = first;
                    first = arr[i];
                    second = temp;
                }
                else if (arr[i] < first && arr[i]> second)
                {
                    second = arr[i];
                    foundSecond = true;
                }
            }
            if (!foundSecond)
            {
                return -1;
            }
            else return second;
        }

        public static int SecondMin(int[] arr)
        {
            if ( arr == null || arr.Length < 2)
                return -1;

            int last = int.MaxValue;
            int beforeLast = int.MaxValue;
            bool foundSecondMin = false;

            for ( int i = 0; i< arr.Length; i++)
            {
                if (arr[i] < last)
                {
                    beforeLast = last;
                    last = arr[i];
                    if (beforeLast != int.MaxValue)
                        foundSecondMin = true;
                }
                else if (arr[i]> last && arr[i] <= beforeLast)
                {
                    beforeLast = arr[i];
                    foundSecondMin = true;
                }
            }
            if (!foundSecondMin)
            {
                return -1;
            }
            else return beforeLast;
        }

        public static int MinPair(int[] arr)
        {
            if (arr == null || arr.Length < 2)
                return -1;

            int minPair = int.MaxValue;
            bool found = false;

            for ( int i = 0; i< arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    if ( arr[i] < minPair )
                    {
                        minPair = arr[i];
                        found = true;
                    }
                }
            }
            if (!found)
            {
                return -1;
            }
            else
            {
                return minPair;
            }
        }
    }
}
