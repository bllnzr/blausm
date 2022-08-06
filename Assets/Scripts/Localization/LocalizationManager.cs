using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TinyMessenger;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LocalizationManager : Singleton<LocalizationManager> {

    [Serializable]
    public class LangDef {
        public String LangCode;
        public List<SystemLanguage> Lang;
    }
    
    [NonSerialized]
    public LangDef[] SupportedLanguages = {
        // first on the list is the default one
        new LangDef {
            LangCode =  "en", 
            Lang = new List<SystemLanguage>{
                SystemLanguage.English
            }
        },
                
    };    
    
    public string LangCode {
        get{ return "en"; }
        set {}
    }

    private string _LoadedLangCode;
    
    private Dictionary<string, LocalisationRecord> _Records = new Dictionary<string, LocalisationRecord>();
    private List<string> _LoadedTranslations = new List<string>();

    private string _CurrentLanguageSuffix;
    private List<string> _TranslationFiles = new List<string>();

    private List<string> _MissingTranslation = new List<string>();

    protected override void Awake() {
        base.Awake();

        _LoadedLangCode = LangCode;
    }

    private bool MissingTranslationsMode {
        get {
            return false;// Application.isPlaying;
        }
    }

    private string PrepareKey(string key) {
        if (key == null) return "";
        var parsedKey = key.ToLower();
        
        parsedKey = Regex.Replace(parsedKey, @"\t|\n|\r|\+", "");        
        parsedKey = parsedKey.Trim();
        
        return parsedKey;
    }
    
    public string Translate(string key) {
        var origKey = key;
        // don't translate anything when not on the game scene or game not running
        if (SceneManager.GetActiveScene().name != "main" || !Application.isPlaying)
            return key;
        
        key = PrepareKey(key);

        if (key.Count(x => x  == '*') == 1)
            return "";

        if (string.IsNullOrEmpty(key))
            return "";
        
        if (_Records.ContainsKey(key)){
            return _Records[key].TranslatedText;
        }

        if (MissingTranslationsMode){
            Debug.Log("MISSING KEY: " + key);
            if(!_MissingTranslation.Contains(key))
                _MissingTranslation.Add(key);
        }

        return origKey;
    }

    public void RegisterFile(string path) {
        Debug.Log($"Registering file {path}");
        
        path = AssetsProvider.UnifyPath(path);
        if (_TranslationFiles.Contains(path)) return;        
        
        _TranslationFiles.Add(path);
        LoadTranslation(GetTranslationPath(path, LangCode));
    }

    public void UnregisterFile(string path) {
        path = AssetsProvider.UnifyPath(path);
        if (!_TranslationFiles.Contains(path)) return;
        
        _TranslationFiles.Remove(path);
        UnloadTranslation(GetTranslationPath(path, LangCode));
    }

    public void ChangeLanguage(string langSuffix) {
        LangCode = langSuffix;        
        ReloadLanguage();
    }

    [ContextMenu("Reload Language")]
    public void ReloadLanguage() {
        if (!string.IsNullOrEmpty(_LoadedLangCode)){
            foreach (var file in _TranslationFiles){
                UnloadTranslation(GetTranslationPath(file, _LoadedLangCode));
            }   
        }
        
        _LoadedLangCode = LangCode;
                
        if (!string.IsNullOrEmpty(LangCode)){
            foreach (var file in _TranslationFiles){
                LoadTranslation(GetTranslationPath(file, LangCode));
            }   
        }
        
        TinyMessengerHub
            .Instance
            .Publish(Msg.LanguageChanged.Get());
        
        _MissingTranslation.Clear();
    }

    private void LoadTranslation(string translationPath) {
        translationPath = AssetsProvider.UnifyPath(translationPath);                
        
        if (_LoadedTranslations.Contains(translationPath)) return;                                
        
        var csvFile = AssetsProvider.LoadCsv(translationPath);
        if (string.IsNullOrEmpty(csvFile)) return;
        
        _LoadedTranslations.Add(translationPath);
        var csvData = CsvReader.LoadFromString(csvFile, true);

        foreach (var line in csvData.Data){
            var key = PrepareKey(line[0]);
            
            if (_Records.ContainsKey(key)){
                Debug.LogWarning("Skipping duplicate key: "+key);
                continue;
            }            
            
            _Records.Add(
                key,
                new LocalisationRecord(translationPath, line));
        }
    }

    private void UnloadTranslation(string translationPath) {
        translationPath = AssetsProvider.UnifyPath(translationPath);
        
        if (!_LoadedTranslations.Contains(translationPath)) return;

        _LoadedTranslations.Remove(translationPath);
        
        var keysToRemove = new List<string>();
        
        foreach(var key in _Records.Keys)
            if(_Records[key].CsvFile == translationPath)
                keysToRemove.Add(key);

        foreach (var key in keysToRemove)
            _Records.Remove(key);
    }
    
    private string GetTranslationPath(
            string fileName,
            string lang_suffix) {                    
        return
            $"{ItemsProvider.DEFAULT_TRANSLATION_LOCATIONS}/{lang_suffix}/{Path.GetFileName(AssetsProvider.UnifyPath(fileName))}.csv";
    }

    [ContextMenu("EXPORT")]
    public void ExportMissingToCSV() {
        var path = "Assets/Resources/missing_strings.csv";
        var writer = new StreamWriter(path, false);
        
        writer.WriteLine("key,translation,comment");

        foreach (var missing in _MissingTranslation)
            writer.WriteLine("\"" + missing + "\",\"\",");                
        
        writer.Close();
    }

    [ContextMenu("CLEAR")]
    public void ClearRecords() {
        _Records.Clear();
    }
}
