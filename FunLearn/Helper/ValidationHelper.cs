namespace FunLearn.Helper
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {

            char[] chars = email.ToCharArray();

            int atSign = 0;

            foreach (char c in chars)
            {
                if (c == 64)
                {
                    atSign++;
                    break;
                }

            }
            bool isHasDomain = email.Contains(".com") || email.Contains(".org") || email.Contains(".net");
            if (atSign >= 1 && isHasDomain)
            {
                return true;
            }

            return false;
        }

        public static bool IsValidPassword(string password)
        {
            char[] chars = password.ToCharArray();
            int digitCount = 0, characterCount = 0, latterCount = 0;
            foreach (char c in chars)
            {
                if ((c >= 33 && c <= 47) || (c >= 58 && c <= 64) || (c >= 91 && c <= 96) || (c >= 123 && c <= 126))
                {
                    ++characterCount;
                }
                else if (c >= 47 && c <= 57)
                {
                    ++digitCount;
                }
                else
                {
                    ++latterCount;
                }
            }

            if (latterCount >= 3 && digitCount >= 2 && characterCount >= 1)
            {
                return true;
            }
            return false;
        }

        public static bool IsValidPhone(string phone)
        {
            string sp = phone.Substring(0, 3);
            if (sp.StartsWith("078") || sp.StartsWith("079") || sp.StartsWith("077"))
            {
                if (phone.Length == 10)
                {
                    bool isParesdtoInt = int.TryParse(phone, out int tempPhone);
                    if (isParesdtoInt)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        public static bool IsValidBirthDate(DateTime date)
        {

            if (DateTime.Now.AddYears(-18) >= date)
            {
                return true;
            }

            return false;
        }
    }
}
