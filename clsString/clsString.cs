namespace StringTools;

public class clsString
{
    private string _Value;

    public clsString()
    {
        _Value = "";
    }
    public clsString(string Value)
    {
        _Value = Value;
    }
    public string Value
    {
        get { return _Value; }
        set { _Value = value; }
    }
    public static short Length(string S1)
    {
        return (short)S1.Length;
    }
    public short Length()
    {
        return (short)_Value.Length;
    }
    public static short CountWords(string S1)
    {
        string Delimiter = " ";
        short Position = 0;
        string Word;
        short Counter = 0;
        while ((Position = (short)S1.IndexOf(Delimiter)) != -1)
        {
            Word = S1.Substring(0, Position);
            if (!string.IsNullOrWhiteSpace(Word))
                Counter++;
            S1 = S1.Remove(0, Position + Delimiter.Length);
        }
        if (S1 != "")
        {
            Counter++;
        }
        return Counter;
    }
    public short CountWords()
    {
        return CountWords(_Value);
    }
    public static string UpperFirstLetterOfEachWord(string S1)
    {
        bool IsFirstLeeter = true;
        char[] Chars = S1.ToCharArray();
        Console.WriteLine($"\nFirst letters of this string: ");
        for (short i = 0; i < Chars.Length; i++)
        {
            if (Chars[i] != ' ' && IsFirstLeeter)
                Chars[i] = Char.ToUpper(Chars[i]);
            IsFirstLeeter = (Chars[i] == ' ' ? true : false);
        }
        return new string(Chars);
    }
    public void UpperFirstLetterOfEachWord()
    {
        _Value = UpperFirstLetterOfEachWord(_Value);
    }
    public static string LowerFirstLetterOfEachWord(string S1)
    {
        bool IsFirstLeeter = true;
        char[] Chars = S1.ToCharArray();
        Console.WriteLine($"\nFirst letters of this string: ");
        for (short i = 0; i < Chars.Length; i++)
        {
            if (Chars[i] != ' ' && IsFirstLeeter)
                Chars[i] = Char.ToLower(Chars[i]);
            IsFirstLeeter = (Chars[i] == ' ' ? true : false);
        }
        return new string(Chars);
    }
    public void LowerFirstLetterOfEachWord()
    {
        _Value = LowerFirstLetterOfEachWord(_Value);
    }
    public static string UpperAllString(string S1)
    {
        char[] Chars = S1.ToCharArray();
        for (short i = 0; i < Chars.Length; i++)
        {
            Chars[i] = Char.ToUpper(Chars[i]);
        }
        return new string(Chars);
    }
    public void UpperAllString()
    {
        _Value = UpperAllString(_Value);
    }
    public static string LowerAllString(string S1)
    {
        char[] Chars = S1.ToCharArray();
        for (short i = 0; i < Chars.Length; i++)
        {
            Chars[i] = Char.ToLower(Chars[i]);
        }
        return new string(Chars);
    }
    public void LowerAllString()
    {
        _Value = LowerAllString(_Value);
    }
    public static char InvertLetterCase(char Char)
    {
        return Char.IsUpper(Char) ? Char.ToLower(Char) : char.ToUpper(Char);
    }
    public static string InvertAllLettersCase(string S1)
    {
        char[] Chars = S1.ToCharArray();
        for (short i = 0; i < Chars.Length; i++)
        {
            Chars[i] = InvertLetterCase(Chars[i]);
        }
        return new string(Chars);
    }
    public void InvertAllLettersCase()
    {
        _Value = InvertAllLettersCase(_Value);
    }
    public enum enWhatToCount
    {
        SmallLetters = 0,
        CapitalLetters = 1,
        All = 3
    }
    public static short CountLetters(string S1, enWhatToCount whatToCount = enWhatToCount.All)
    {
        if (whatToCount == enWhatToCount.All)
            return (short)S1.Length;
        short Counter = 0;
        for (short i = 0; i < S1.Length; i++)
        {
            if (whatToCount == enWhatToCount.CapitalLetters && Char.IsUpper(S1[i]))
                Counter++;
            if (whatToCount == enWhatToCount.SmallLetters && Char.IsLower(S1[i]))
                Counter++;
        }
        return Counter;
    }
    public static short CountCapitalLetters(string S1)
    {
        short Counter = 0;
        for (short i = 0; i < S1.Length; i++)
        {
            if (Char.IsUpper(S1[i]))
                Counter++;
        }
        return Counter;
    }
    public short CountCapitalLetters()
    {
        return CountCapitalLetters(_Value);
    }
    public static short CountSmallLetters(string S1)
    {
        short Counter = 0;
        for (short i = 0; i < S1.Length; i++)
        {
            if (Char.IsLower(S1[i]))
                Counter++;
        }
        return Counter;
    }
    public short CountSmallLetters()
    {
        return CountSmallLetters(_Value);
    }
    public static short CountSpecificLetter(string S1, char Letter, bool MatchCase = true)
    {
        short Counter = 0;
        for (short i = 0; i < S1.Length; i++)
        {
            if (MatchCase)
            {
                if (S1[i] == Letter)
                    Counter++;
            }
            else
            {
                if (char.ToLower(S1[i]) == char.ToLower(Letter))
                    Counter++;
            }
        }
        return Counter;
    }
    public short CountSpecificLetter(char Letter, bool MatchCase = true)
    {
        return CountSpecificLetter(_Value, Letter, MatchCase);
    }
    public static bool IsVowel(char Ch)
    {
        Ch = char.ToLower(Ch);
        return ((Ch == 'a') || (Ch == 'e') || (Ch == 'i') || (Ch == 'o') || (Ch == 'u'));
    }
    public static short CountVowels(string S1)
    {
        short Counter = 0;
        for (short i = 0; i < S1.Length; i++)
        {
            if (IsVowel(S1[i]))
                Counter++;
        }
        return Counter;
    }
    public short CountVowels()
    {
        return CountVowels(_Value);
    }
    public static List<string> Split(string S1, string Delimiter)
    {
        List<string> LStrings = new List<string>();
        short Position = 0;
        string Word;
        short Counter = 0;
        while ((Position = (short)S1.IndexOf(Delimiter)) != -1)
        {
            Word = S1.Substring(0, Position);
            if (!string.IsNullOrWhiteSpace(Word))
                LStrings.Add(Word);
            S1 = S1.Remove(0, Position + Delimiter.Length);
        }
        if (S1 != "")
        {
            LStrings.Add(S1);
        }
        return LStrings;
    }
    public List<string> Split(string Delimiter)
    {
        return Split(_Value, Delimiter);
    }
    public static string TrimLeft(string S1)
    {
        for (short i = 0; i < S1.Length; i++)
        {
            if (S1[i] != ' ')
                return S1.Substring(i, S1.Length - i);
        }
        return "";
    }
    public void TrimLeft()
    {
        _Value = TrimLeft(_Value);
    }
    public static string TrimRight(string S1)
    {
        for (short i = (short)((short)S1.Length - 1); i >= 0; i--)
        {
            if (S1[i] != ' ')
                return S1.Substring(0, i + 1);
        }
        return "";
    }
    public void TrimRight()
    {
        _Value = TrimRight(_Value);
    }
    public static string Trim(string S1)
    {
        return TrimLeft(TrimRight(S1));
    }
    public void Trim()
    {
        _Value = Trim(_Value);
    }
    public static string JoinString(List<string> LStrings, string Delimiter)
    {
        string S = "";
        foreach (string s in LStrings)
        {
            S += $"{s}{Delimiter}";
        }
        return S.Substring(0, (S.Length - Delimiter.Length));
    }
    public static string JoinString(string[] arrStrings, short Length, string Delimiter)
    {
        string S = "";
        for(short i = 0; i < Length; i++)
        {
            S += $"{arrStrings[i]}{Delimiter}";
        }
        return S.Substring(0, (S.Length - Delimiter.Length));
    }
    public static string ReverseWordsInString(string S)
    {
        List<string> LStrings = Split(S, " ");
        string S2 = "";
        int i = LStrings.Count;
        while (i > 0)
        {
            S2 += LStrings[--i] + " ";
        }
        return S2.Substring(0, S2.Length - 1);
    }
    public void ReverseWordsInString()
    {
        _Value = ReverseWordsInString(_Value);
    }
    public static string ReplaceWord(string S, string WordToReplace, string ReplaceTo, bool MatchCase = true)
    {
        List<string> LString = Split(S, " ");
        for (short i = 0; i < LString.Count; i++)
        {
            if (MatchCase)
            {
                if (LString[i] == WordToReplace)
                {
                    LString[i] = ReplaceTo;
                }
            }
            else
            {
                if (LowerAllString(LString[i]) == LowerAllString(WordToReplace))
                {
                    LString[i] = ReplaceTo;
                }
            }
        }
        return JoinString(LString, " ");
    }
    public string ReplaceWord(string WordToReplace, string ReplaceTo)
    {
        return ReplaceWord(_Value, WordToReplace, ReplaceTo);
    }
    public static string RemovePunctuations(string S)
    {
        string S2 = "";
        for (short i = 0; i < S.Length; i++)
        {
            if (!char.IsPunctuation(S[i]))
            {
                S2 += S[i];
            }
        }
        return S2;
    }
    public void RemovePunctuations()
    {
        _Value = RemovePunctuations(_Value);
    }
}