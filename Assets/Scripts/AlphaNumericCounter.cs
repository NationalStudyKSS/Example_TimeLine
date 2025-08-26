using UnityEngine;
using System.Numerics;

public class AlphaNumericCounter : MonoBehaviour
{
    private void Start()
    {
        Debug.Log($"1c + 1b = {Add("1c", "1b")}");

        Debug.Log($"1c = {GetNumber("1c")}");

        DisplayExamples();
    }

    string NumberToAlphaNumeric(BigInteger number)
    {
        if (number < 0) return "-" + NumberToAlphaNumeric(-number);
        
        if (number < 1000) return number.ToString();

        char suffix = 'a';
        BigInteger divisor = 1000;

        while (number >= divisor * 1000)
        {
            divisor *= 1000;
            suffix++;
        }
        return $"1{suffix}";
    }

    BigInteger GetNumber(string alphaNumeric)
    {
        if (string.IsNullOrEmpty(alphaNumeric))
        {
            Debug.Log("Empty String");
            return 0;
        }

        if (alphaNumeric[0] == '-')
            return -GetNumber(alphaNumeric.Substring(1));

        if(BigInteger.TryParse(alphaNumeric, out BigInteger result))
            return result;

        if (alphaNumeric.Length != 2 || alphaNumeric[0] != '1')
        {
            Debug.Log("잘못된 숫자 포맷입니다.");
            return 0;
        }

        char suffix = alphaNumeric[1];

        if(suffix < 'a' || suffix > 'z')
        {
            Debug.Log("잘못된 접미사입니다.");
            return 0;
        }

        int power = suffix - 'a' + 1;

        return BigInteger.Pow(1000, power);
    }

    public string Add(string a, string b)
    {
        BigInteger numA = GetNumber(a);
        BigInteger numB = GetNumber(b);
        return NumberToAlphaNumeric(numA + numB);
    }

    public string Subtract(string a, string b)
    {
        BigInteger numA = GetNumber(a);
        BigInteger numB = GetNumber(b);
        return NumberToAlphaNumeric(numA - numB);
    }

    public string Multiply(string a, string b)
    {
        BigInteger numA = GetNumber(a);
        BigInteger numB = GetNumber(b);
        return NumberToAlphaNumeric(numA * numB);
    }

    public string Divide(string a, string b)
    {
        BigInteger numA = GetNumber(a);
        BigInteger numB = GetNumber(b);
        if (numB == 0)
        {
            Debug.Log("0으로 나눌 수 없습니다.");
            return "0";
        }
        return NumberToAlphaNumeric(numA / numB);
    }

    void DisplayExamples()
    {
        Debug.Log($"Add: 1c + 1b = {Add("1c", "1b")}");
        Debug.Log($"Subtract: 1c - 1b = {Subtract("1c", "1b")}");
        Debug.Log($"Multiply: 1c * 1b = {Multiply("1c", "1b")}");
        Debug.Log($"Divide: 1c / 1b = {Divide("1c", "1b")}");
        Debug.Log($"999 + 10 = {Add("999", "10")}");
        Debug.Log($"1b - 100 = {Subtract("1b", "100")}");

        BigInteger[] exampleNumbers = {999, 1000, 1500, 999999, 1000000, 2500000, 1000000000, 1234567890123};
        foreach (var num in exampleNumbers)
        {
            Debug.Log($"{num} -> {NumberToAlphaNumeric(num)} -> {GetNumber(NumberToAlphaNumeric(num))}");
        }

        string[] testCases = {"1", "999", "1000", "1b", "1c", "1d", "1z", "10", "5000", "1a", "-1b", "-1500"};
    }
}
