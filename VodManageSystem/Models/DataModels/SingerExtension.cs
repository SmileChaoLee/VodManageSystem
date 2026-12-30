using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace VodManageSystem.Models.DataModels
{
    public partial class Singer
    {
        /// <summary>
        /// Copies the columns from.
        /// </summary>
        /// <param name="singer">Singer.</param>
        public void CopyColumnsFrom(Singer singer)
        {
            Id = singer.Id;
            SingNa = singer.SingNa;
            Sex = singer.Sex;
            Chor = singer.Chor;
            Hot = singer.Hot;
            PicFile = singer.PicFile;
        }

        /// <summary>
        /// Copies from another singer
        /// </summary>
        /// <param name="singer">Singer.</param>
        public void CopyFrom(Singer singer)
        {
            CopyColumnsFrom(singer);
        }
    }
}
