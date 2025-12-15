using UnityEngine;
using System.Text.RegularExpressions;

public static class PasswordStrength
{
    public static int Evaluate(string pwd)
    {
        if (string.IsNullOrEmpty(pwd)) return 0;
        int score = 0;
        if (pwd.Length >= 12) score += 2; else if (pwd.Length >= 8) score += 1;
        if (Regex.IsMatch(pwd, "[A-Z]")) score++;
        if (Regex.IsMatch(pwd, "[a-z]")) score++;
        if (Regex.IsMatch(pwd, "[0-9]")) score++;
        if (Regex.IsMatch(pwd, "[^A-Za-z0-9]")) score++;
        string[] common = {"password","123456","qwerty"};
        foreach(var c in common) if (pwd.ToLower().Contains(c)) score -= 2;
        return Mathf.Clamp(score, 0, 7);
    }
}
