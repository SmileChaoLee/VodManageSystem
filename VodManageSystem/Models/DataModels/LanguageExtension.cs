using System;
namespace VodManageSystem.Models.DataModels
{
    /// <summary>
    /// Language extension.
    /// </summary>
    public partial class Language
    {
        /// <summary>
        /// Copies from another language.
        /// </summary>
        /// <param name="language">Language.</param>
        public void CopyColumnsFrom(Language language)
        {
            Id = language.Id;
            LangNa = language.LangNa;
        }

        /// <summary>
        /// Copies from.
        /// </summary>
        /// <param name="language">Language.</param>
        public void CopyFrom(Language language)
        {
            CopyColumnsFrom(language);
        }
    }
}
