using System;
using System.Collections.Generic;

[Serializable]
public class LocalisationRecord
{
    public string TranslatedText;

    public string CsvFile;

    public LocalisationRecord(string filePath, List<string> data)
    {
        CsvFile = filePath;
        TranslatedText = data[1];
    }
}
