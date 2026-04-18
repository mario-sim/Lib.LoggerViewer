namespace Lib.LoggerViewer {
    /// <summary>
    /// Допустимые символы-разделители колонок
    /// </summary>
    public enum CsvColumnDelimiterMode {
        /// <summary>
        /// Automatically detect from regional settings.
        /// </summary>
        Auto = 0,
        /// <summary>
        /// Comma (ASCII 44).
        /// </summary>
        Comma = 1,
        /// <summary>
        /// Semicolon (ASCII 59).
        /// </summary>
        Semicolon = 2,
        /// <summary>
        /// Tab character (ASCII 9).
        /// </summary>
        Tab = 3,
        /// <summary>
        /// Pipe character (ASCII 124).
        /// </summary>
        Pipe = 4,
        /// <summary>
        /// Space character (ASCII 32).
        /// </summary>
        Space = 5,
        /// <summary>
        /// Custom string, specified by the CustomDelimiter.
        /// </summary>
        Custom = 6
    }
}