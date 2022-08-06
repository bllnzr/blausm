using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class CsvData
{
    #region Class
    public List<List<String>> Data = new List<List<string>>();

    public List<String> HeaderKeys = new List<string>();

    public int RecordCount;

    public int ColumnCount;

    public bool HasHeader = false;

    bool headerDone = false;

    public CsvData(bool hasHeader = false)
    {
        HasHeader = hasHeader;
    }


    public void AddRecord(List<string> items)
    {

        ColumnCount = Mathf.Max(ColumnCount, items.Count);
        if (HasHeader && !headerDone)
        {
            headerDone = true;
            //	Debug.Log("Add Header keys:"+string.Join(",",items.ToArray()));
            HeaderKeys = new List<string>(items);
        }
        else
        {

            //	Debug.Log("Add Entries: "+items.Count+" Items :"+string.Join(",",items.ToArray()));
            Data.Add(new List<string>(items));
        }

        RecordCount = Data.Count;
    }

    public void OnParseEnded()
    {
        foreach (List<string> _row in Data)
        {
            if (_row.Count < ColumnCount)
            {
                _row.AddRange(Enumerable.Repeat(string.Empty, ColumnCount - _row.Count));
                //	Debug.Log("addrange :"+_row.Count);
            }

        }

    }


    public string GetFieldAt(int record, int column, bool logErrors = true)
    {
        if (Data.Count <= record)
        {
            Debug.LogError("GetFieldAt record out of range. Data.Count=" + Data.Count + " record =" + record);
            return String.Empty;
        }
        if (Data[record].Count <= column)
        {
            Debug.LogError("GetFieldAt column out of range.  Data.Count=" + Data.Count + " record =" + record + " Data[record].Count=" + Data[record].Count + " column=" + column);
            return String.Empty;
        }

        return Data[record][column];
    }

    public string GetFieldAt(int record, string key)
    {
        if (!HasHeader)
        {
            Debug.LogError("GetFieldAt trying to access csvData with no header");
            return String.Empty;
        }

        if (Data.Count <= record)
        {
            Debug.LogError("GetFieldAt record out of range. Data.Count=" + Data.Count + " record =" + record);
            return String.Empty;
        }

        int _column = HeaderKeys.IndexOf(key);
        if (Data[record].Count <= _column)
        {
            Debug.LogError("GetFieldAt column out of range.  Data.Count=" + Data.Count + " record =" + record + " Data[record].Count=" + Data[record].Count + " column=" + _column);
            return String.Empty;
        }

        return Data[record][_column];
    }

    public string[] GetRecordAt(int record)
    {
        if (Data.Count <= record)
        {
            Debug.LogError("GetRecordAt record index out of range. Data.Count=" + Data.Count + " record =" + record);
            return new string[ColumnCount];
        }

        return Data[record].ToArray();
    }

    #endregion
}

public class CsvReader
{
    public static CsvData LoadFromString(string file_contents, bool hasHeader = false)
    {
        var _result = new CsvData(hasHeader);

        var file_length = file_contents.Length;

        // read char by char and when a , or \n, perform appropriate action
        var cur_file_index = 0; // index in the file
        var cur_line = new List<string>(); // current line of data
        var cur_item = new StringBuilder("");
        var inside_quotes = false; // managing quotes

        while (cur_file_index < file_length)
        {
            char c = file_contents[cur_file_index++];

            switch (c)
            {
                case '"':
                    if (!inside_quotes)
                    {
                        inside_quotes = true;
                    }
                    else
                    {
                        if (cur_file_index == file_length)
                        {
                            // end of file
                            inside_quotes = false;
                            goto case '\n';
                        }
                        else if (file_contents[cur_file_index] == '"')
                        {
                            // double quote, save one
                            cur_item.Append("\"");
                            cur_file_index++;
                        }
                        else
                        {
                            // leaving quotes section
                            inside_quotes = false;
                        }
                    }
                    break;
                case '\r':
                    // ignore it completely
                    //Debug.Log("OUPPS found a \\r");
                    break;

                case ',':
                    goto case '\n';
                case '\n':
                    if (inside_quotes)
                    {
                        // inside quotes, this characters must be included
                        cur_item.Append(c);
                    }
                    else
                    {
                        // end of current item
                        cur_line.Add(cur_item.ToString());
                        cur_item.Length = 0;
                        if (c == '\n' || cur_file_index == file_length)
                        {
                            _result.AddRecord(cur_line);
                            cur_line.Clear();
                        }
                    }
                    break;
                default:
                    // other cases, add char
                    cur_item.Append(c);
                    break;
            }
        }

        // fix for last item of last line not using quotes
        if (cur_item.Length != 0)
        {
            // end of current item
            cur_line.Add(cur_item.ToString());
            cur_item.Length = 0;
            _result.AddRecord(cur_line);
            cur_line.Clear();
        }

        _result.OnParseEnded();

        return _result;
    }
}
