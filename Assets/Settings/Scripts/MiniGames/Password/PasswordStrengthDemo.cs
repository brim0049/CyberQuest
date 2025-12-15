using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

public class PasswordStrengthDemo : MonoBehaviour
{
    [Header("Refs")]
    public TMP_InputField pwdInput;
    public Slider strengthSlider;
    public TMP_Text strengthLabel;

    [Header("Criteria Toggles")]
    public Toggle critLength;   // ≥12
    public Toggle critUpper;    // A-Z
    public Toggle critDigit;    // 0-9
    public Toggle critSymbol;   // non alphanum

    void Start()
    {
        // écouteur: quand le texte change, on recalcule
        pwdInput.onValueChanged.AddListener(OnPwdChanged);
        OnPwdChanged(pwdInput.text);
    }

    void OnPwdChanged(string pwd)
    {
        int score = Evaluate(pwd);
        strengthSlider.value = score;
        if (strengthLabel) strengthLabel.text = $"Force : {score}/7";

        // met à jour les coches de critères
        critLength.isOn = pwd.Length >= 12;
        critUpper.isOn  = Regex.IsMatch(pwd, "[A-Z]");
        critDigit.isOn  = Regex.IsMatch(pwd, "[0-9]");
        critSymbol.isOn = Regex.IsMatch(pwd, "[^A-Za-z0-9]");
    }

    // même logique que dans le guide; garde-la simple ici
    int Evaluate(string pwd)
    {
        if (string.IsNullOrEmpty(pwd)) return 0;
        int score = 0;
        if (pwd.Length >= 12) score += 2;
        else if (pwd.Length >= 8) score += 1;

        if (Regex.IsMatch(pwd, "[A-Z]")) score++;
        if (Regex.IsMatch(pwd, "[a-z]")) score++;
        if (Regex.IsMatch(pwd, "[0-9]")) score++;
        if (Regex.IsMatch(pwd, "[^A-Za-z0-9]")) score++;

        string[] common = { "password", "123456", "qwerty" };
        foreach (var c in common) if (pwd.ToLower().Contains(c)) score -= 2;

        return Mathf.Clamp(score, 0, 7);
    }
}
