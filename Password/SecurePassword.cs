using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Password;

public class SecurePassword : Password
{
    private readonly List<String> _keyboardSequences = new List<string> {
        "qwertyuiop[]", @"asdfghjkl;'\", "§zxcvbnm,./",
        "1234567890-=", "!@#$%^&*()_+",
        "йцукенгшщзхъ", "фывапролджэё", ">ячсмитьбю/"
    };

    private List<String> _personalInfo;

    public SecurePassword(string password, ICollection<string> personalInfo) : base(password)
    {
        _personalInfo = new List<string>(personalInfo);
        CheckSecure();
    }
    
    public void CheckSecure()
    {
        if (password.Length <= 12)
        {
            throw new Exception("Password is too short");
        }
        
        if (!Regex.IsMatch(password, "[a-z]") ||
            !Regex.IsMatch(password, "[A-Z]") ||
            !Regex.IsMatch(password,  @"\d") ||
            !Regex.IsMatch(password, "[^a-zA-Z0-9]"))
        {
            throw new Exception("Password must contain at least one letter, one digit, one special character");
        }
        
        if (ContainsKeyboardSequence(password.ToLower()))
        {
            throw new Exception("Password must not contains a keyboard sequence");
        }
        
        if (ContainsPersonalInfo(password))
        {
            throw new Exception("Password must not contains a personal info");
        }
    }
    
    private bool ContainsKeyboardSequence(string pass)
    {
        foreach (var sequence in _keyboardSequences)
        {
            for (int i = 0; i <= sequence.Length - 3; i++)
            {
                string seq = sequence.Substring(i, 3);
                string revSec = new string(seq.Reverse().ToArray());

                
                if (pass.Contains(seq) || pass.Contains(revSec))
                {
                    return true;
                }
            }
        }
        return false;
    }
    
    private bool ContainsPersonalInfo(string pass)
    {
        string passLower = pass.ToLower();
        
        foreach (string info in _personalInfo)
        {
            if (string.IsNullOrEmpty(info)) continue;

            string infoLower = info.ToLower();
            
            
            if (passLower.Contains(infoLower))
            {
                return true;
            }
            
            if (infoLower.Length >= 2 && IsYearRelated(info))
            {
                
                string lastTwo = infoLower.Substring(infoLower.Length - 2);
                if (passLower.Contains(lastTwo))
                {
                    return true;
                }
            }
        }
        return false;
    }

    
    private bool IsYearRelated(string info)
    {
        return Regex.IsMatch(info, @"\d{4}");
    }
    
    
    
    
}