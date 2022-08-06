
/* Iståke Locations API */

using System;
using System.Net;
using System.Collections.Generic;

namespace Istaake.Locations {

    /// Represents a spoken language
    [Serializable]
    public class Language {
        // 2-character language code
        public string languageCodeShort;
        // 3-character language code
        public string languageCode;
        // English name of the language
        public string englishName;
        // Native name of the language
        public string nativeName;

        /// The following properties are included for backwards-compatibility with previous versions; this usage is deprecated and you should use lowerCamelCase instead.
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string LanguageCodeShort { get { return languageCodeShort; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string LanguageCode { get { return languageCode; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string EnglishName { get { return englishName; } }
        [Obsolete("Deprecated UpperCamelCase property names: replace with lowerCamelCase.")]
        public string NativeName { get { return nativeName; } }
    }

}