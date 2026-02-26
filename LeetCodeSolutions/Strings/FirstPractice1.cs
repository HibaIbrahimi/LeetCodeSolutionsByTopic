using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodeSolutions.Strings
{
    public class FirstPractice1
    {
        public static string ReverseString ( string s)
        {
            if (string.IsNullOrEmpty(s))
                return "";
            StringBuilder sb = new StringBuilder ();
            for (int i = s.Length - 1; i >= 0; i--)
            {
                sb.Append (s [i]);
            }
            string t = sb.ToString();
            return t;
        }
        public static bool isPalindrome( string s )
        {
            if (s == null) return false;

            int left = 0;
            int right = s.Length - 1;
            
            while ( left <= right )
            {
                if (!s[left].Equals(s[right]))
                {
                    return false;
                }
                else
                {
                    left++;
                    right--;
                }
            }
            return true;
        }

        public static Dictionary<char, int> CharFrequency(string s)
        {
            Dictionary<char,int> dict = new Dictionary<char,int>();

            if (s == null) return new Dictionary<char, int>();

            for ( int i = 0; i< s.Length; i++ )
            {
                if (dict.ContainsKey(s[i]))
                {
                    dict[s[i]]++;
                }
                else
                    dict[s[i]]=1;
            }
            return dict;
        }

        public static int FirstUniqueChar(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return -1;
            Dictionary<char, int> dict = new Dictionary<char, int>();
            //Remplissage de dictionnaire
            for (int i = 0; i< s.Length;i++)
            {
                if ( dict.ContainsKey(s[i]))
                {
                    dict[s[i]]++;
                }
                else { dict[s[i]]=1; }
            }
            for (int i = 0;i<s.Length; i++)
            {
                //detecter
                if (dict[s[i]] == 1)
                {
                    return i;
                }
            }

            return -1;
        }

        public static bool IsAnagram(string s, string t)
        {
            if (s == null || t == null || s.Length != t.Length)
                return false;
            Dictionary<char,int> dict = new Dictionary<char,int>();

            //Remplissage de Dictionary
            for ( int i = 0;i< s.Length;i++)
            {
                if (dict.ContainsKey(s[i]))
                {
                    dict[s[i]]++;
                }
                else dict[s[i]]= 1;

                if (dict.ContainsKey(t[i]))
                {
                    dict[t[i]]--;
                }
                else dict[t[i]] = -1;
            }

            if (dict.Values.All(v => v == 0)) { return true; }
            return false;
        }
    }
}

