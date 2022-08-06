using System;
using System.Collections.Generic;

[Serializable]
public class HistoryWrapper
{
    public List<SentJBHistory> List;
}

[Serializable]
public class SentJBHistory
{
    public string receipt_phone;

    public string created_date;

    public string receipt_name;

    public string receipt_email;
}
