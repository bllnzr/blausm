using System;
using System.Collections.Generic;

[Serializable]
public class FAQModel
{
    [Serializable]
    public class FAQEntry
    {
        public int id;

        public string answer;

        public string question;
    }

    public List<FAQEntry> List;
}
