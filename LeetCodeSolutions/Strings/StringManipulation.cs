using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LeetCodeSolutions.Strings
{
    public class StringManipulation
    {
        public static bool IsValidPalindrome(string s)
        {
            if (s == null || s.Length == 0)
                return false;

            string clean = Regex.Replace(s, @"[^a-zA-Z0-9]", "").ToLower();

            int left = 0;
            int right = clean.Length - 1;

            while (left <= right) {
                if (!(clean[left] == clean[right]))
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

        public static int LengthOfLongestSubstring(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;

            int Count = 0;
            int MaxCount = 0;
            
            Dictionary<char, int> map = new Dictionary<char, int>();
            for ( int i = 0; i<s.Length; i++ )
            {
                if (!map.ContainsKey(s[i]))
                {
                    Count++;
                    map[s[i]] = i;
                    MaxCount = Math.Max(MaxCount, Count);
                }
                else
                {

                    Count = 0;
                    map.Clear();

                    if (!map.ContainsKey(s[i]))
                    {
                        Count++;
                        map[s[i]] = 1;
                        
                    }   
                }
            }
            return MaxCount;
        }
        //sliding window principe
        public static int LengthOfLongestSubstring2(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;

            var map = new Dictionary<char, int>();
            int left = 0;
            int maxLen = 0;

            for (int right = 0; right < s.Length; right++)
            {
                char c = s[right];

                if (map.ContainsKey(c) && map[c] >= left)
                {
                    left = map[c] + 1;
                }

                map[c] = right;
                maxLen = Math.Max(maxLen, right - left + 1);
            }

            return maxLen;
        }

        public static int maxlong ( string s)
        {
            if ( s == null || s.Length == 0)
            {
                return 0;
            }
            int left = 0;
            int maxlengeur = 0;

            Dictionary<int,int> map = new Dictionary<int,int>();

            for ( int rigth = 0; rigth < s.Length; rigth++ )
            {
                char c = s[rigth];

                if (map.ContainsKey(c) && map[c] >= left)
                {
                    left = map[c] + 1;
                }
                map[c] = rigth;
                maxlengeur = Math.Max(maxlengeur, rigth - left + 1);
            }
            return maxlengeur;
        }

        public static List<List<string>> GroupAnagrams(string[] strs)
        {
            if ( strs == null || strs.Length == 0 )
                return new List<List<string>>();

            Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
            for ( int i = 0; i < strs.Length; i++ )
            {
                string s = strs[i];
                if ( map.ContainsKey(s) )
                {

                }
            }
        }

        public static string MinWindow(string s, string t)
        {
            if (s == null || s.Length == 0 || t == null || t.Length == 0)
                return "";

            Dictionary<char,char> map = new Dictionary<char,char>();

            int left = 0;
            string minWindow = "";

            for ( int rigth = 0; rigth < s.Length; rigth++ )
            {
                char c = s[rigth];
                if ( ( map.ContainsKey())
                {
                    
                }
            }

        }
    }
}
