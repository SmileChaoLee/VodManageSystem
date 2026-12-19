using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using VodManageSystem.Models;
using VodManageSystem.Models.Dao;
using VodManageSystem.Models.DataModels;
using VodManageSystem.Utilities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VodManageSystem.Api.Controllers
{
    [Route("api/[controller]")]
    public class SongsController : Controller
    {
        private readonly KtvSystemDBContext _context;
        private readonly SongsManager _songsManager;
        private readonly LanguagesManager _languagesManager;
        private readonly SingersManager _singersManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:VodManageSystem.Controllers.SongController"/> class.
        /// </summary>
        /// <param name="context">Context.</param>
        /// <param name="songsManager">Song manager.</param>
        /// <param name="languagesManager">Language manager.</param>
        /// <param name="singersManager">Singer manager.</param>
        public SongsController(KtvSystemDBContext context, SongsManager songsManager, LanguagesManager languagesManager, SingersManager singersManager)
        {
            _context = context;
            _songsManager = songsManager;
            _languagesManager = languagesManager;
            _singersManager = singersManager;
        }

        // GET: api/values
        [HttpGet]
        public string Get()
        {
            Console.WriteLine("Get all songs.");

            StateOfRequest mState = new("SongNo")
            {
                CurrentPageNo = 1,
                PageSize = 10
            };

            // List<Song> songs = await _songsManager.GetAllSongs(mState);
            // get the first 50 songs
            List<Song> songs = _songsManager.GetOnePageOfSongs(mState);

            JObject jObjectForAll = new()
            {
                { "pageNo", mState.CurrentPageNo },
                { "pageSize", mState.PageSize },
                { "totalRecords", mState.TotalRecords },
                { "totalPages", mState.TotalPages }
            };
            JObject jObject;
            JArray jArray = new JArray();
            for (int i = 0; i < songs.Count; i++)
            {
                Song song = songs[i];
                jObject = JsonUtil.ConvertSongToJsonObject(song);
                jArray.Add(jObject);
            }
            jObjectForAll.Add("songs", jArray);

            return jObjectForAll.ToString();
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<string> Get(int id)
        {
            // get one song
            Console.WriteLine("Get(int id) = " + id);
            Song song = await _songsManager.FindOneSongById(id);
            JObject jObject = JsonUtil.ConvertSongToJsonObject(song);
            JObject returnJSON = new JObject
            {
                { "song", jObject }
            };
            return returnJSON.ToString();
        }

        // GET api/values/10/1
        [HttpGet("{pageSize}/{pageNo}")]
        public string Get(int pageSize, int pageNo)
        {
            Console.WriteLine("HttpGet[\"{pageSize}/{pageNo}\")]");
            JObject jObjectForAll = GetSongs(pageSize, pageNo, "");
            return jObjectForAll.ToString();
        }

        // GET api/values/10/1/"SongNo"
        [HttpGet("{pageSize}/{pageNo}/{orderBy}")]
        public string Get(int pageSize, int pageNo, string orderBy)
        {
            Console.WriteLine("HttpGet[\"{ pageSize}/{ pageNo}/{orderBy}\")]");
            JObject jObjectForAll = GetSongs(pageSize, pageNo, orderBy);
            return jObjectForAll.ToString();
        }

        // GET api/values/10/1/"SongNo"/"10"    // filter is number of words
        [HttpGet("{pageSize}/{pageNo}/{orderBy}/{numWords}")]
        public string Get(int pageSize, int pageNo, string orderBy, string numWords)
        {
            Console.WriteLine("HttpGet[\"{pageSize}/{pageNo}/{orderBy}/{numWords}\")]");
            JObject jObjectForAll = GetSongs(pageSize, pageNo, orderBy, numWords);
            return jObjectForAll.ToString();
        }


        // GET api/values/10/1/"SongNo"/true/"愛你"    // filter is a part of song name
        [HttpGet("{pageSize}/{pageNo}/{orderBy}/{useFilter}/{filter}")]
        public string Get(int pageSize, int pageNo, string orderBy, bool useFilter, string filter)
        {
            Console.WriteLine("HttpGet[\"{pageSize}/{pageNo}/{orderBy}/{useFilter}/{filter}\")]");
            JObject jObjectForAll = GetSongsWithFilter(pageSize, pageNo, orderBy, useFilter, filter);
            return jObjectForAll.ToString();
        }

        [HttpGet("[Action]/{pageSize}/{pageNo}")]
        public string NewSongs(int pageSize, int pageNo)
        {
            Console.WriteLine("HttpGet[\"/NewSongs/{ pageSize}/{ pageNo}\")]");
            return NewSongs(pageSize, pageNo, "");
        }

        [HttpGet("[Action]/{pageSize}/{pageNo}/{filter}")]
        public string NewSongs(int pageSize, int pageNo, string filter)
        {
            Console.WriteLine("HttpGet[\"/NewSongs/{ pageSize}/{ pageNo}/{filter}\")]");
            return GetNewSongsOrHotSong(pageSize, pageNo, filter, 0);
        }

        [HttpGet("[Action]/{pageSize}/{pageNo}")]
        public string HotSongs(int pageSize, int pageNo)
        {
            Console.WriteLine("HttpGet[\"/HotSongs/{ pageSize}/{ pageNo}\")]");
            return HotSongs(pageSize, pageNo, "");
        }

        [HttpGet("[Action]/{pageSize}/{pageNo}/{filter}")]
        public string HotSongs(int pageSize, int pageNo, string filter)
        {
            Console.WriteLine("HttpGet[\"/HotSongs/{ pageSize}/{ pageNo}/{filter}\")]");
            return GetNewSongsOrHotSong(pageSize, pageNo, filter, 1);
        }                

        // POST api/values
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }

        // PUT api/values/5
        // Updates one song to Song table
        [HttpPut("{id}")]
        public async Task<int> Put(int id, [FromBody]Song song)
        {
            Console.WriteLine("HttpPut[\"{id}\")]");
            Console.WriteLine("id = " + id + "song = " + song);
            int result = await _songsManager.UpdateOneSongById(id, song);
            Console.WriteLine("result = " + result);
            int isSuccessful;
            if (result == ErrorCodeModel.Succeeded || result == ErrorCodeModel.SongNotChanged)
            {
                // succeeded to update
                Console.WriteLine("succeeded to update");
                isSuccessful = 1;

            }
            else
            {
                // failed to update
                Console.WriteLine("failed to update");
                // Returns 400 Bad Request so Android knows it failed
                isSuccessful = -1;
            }
            Console.WriteLine("isSuccessful = " + isSuccessful);
            return isSuccessful;
        
        }

        // DELETE api/values/5
        [HttpDelete("{id}")]
        public async Task<int> Delete(int id)
        {
            Console.WriteLine($"HttpDelete[\"{id}\")]");
            int result = await _songsManager.DeleteOneSongById(id);
            Console.WriteLine($"result = {result}");
            // 1 = deleted, -1 = failed (same convention as Put)
            return result == ErrorCodeModel.Succeeded ? 1 : -1;
        }

        private JObject GetSongs(int pageSize, int pageNo, string orderBy)
        {
            Console.WriteLine("GetSongs.pageSize = " + pageSize + ", pageNo = " + pageNo + ", orderBy = " + orderBy);
            return GetSongs(pageSize, pageNo, orderBy, "");    
        }

        private JObject GetSongs(int pageSize, int pageNo, string orderBy, string numWords)
        {
            Console.WriteLine("GetSongs.pageSize = " + pageSize + ", pageNo = " + pageNo + ", orderBy = " + orderBy + ", numWords = " + numWords);
            string orderByParam;
            if (string.IsNullOrEmpty(orderBy))
            {
                orderByParam = "";
            }
            else
            {
                orderByParam = orderBy.Trim();
            }

            StateOfRequest mState = new(orderByParam)
            {
                PageSize = pageSize,
                CurrentPageNo = pageNo
            };
            List<Song> songs = _songsManager.GetOnePageOfSongs(mState, numWords);

            JObject jObjectForAll = new()
            {
                { "pageNo", mState.CurrentPageNo },
                { "pageSize", mState.PageSize },
                { "totalRecords", mState.TotalRecords },
                { "totalPages", mState.TotalPages }
            };
            JObject jObject;
            JArray jArray = new();
            foreach (var song in songs)
            {
                jObject = JsonUtil.ConvertSongToJsonObject(song);
                jArray.Add(jObject);
            }
            jObjectForAll.Add("songs", jArray);

            return jObjectForAll;
        }

        private JObject GetSongsWithFilter(int pageSize, int pageNo, string orderBy, bool useFilter, string filter)
        {
            string logStr = $"GetSongsWithFilter";
            Console.WriteLine($"{logStr}.pageSize = {pageSize}, pageNo = {pageNo}, orderBy = {orderBy}, useFilter = {useFilter}, filter = {filter}");
            string orderByParam;
            if (string.IsNullOrEmpty(orderBy))
            {
                orderByParam = "";
            }
            else
            {
                orderByParam = orderBy.Trim();
            }
            StateOfRequest mState = new(orderByParam)
            {
                PageSize = pageSize,
                CurrentPageNo = pageNo,                
            };
            if (useFilter)
            {
                mState.QueryCondition = filter.Trim();
            } else
            {
                mState.QueryCondition = "";
            }
            List<Song> songs = _songsManager.GetOnePageOfSongsWithFilter(mState);
            Console.WriteLine($"{logStr}.songs.Count = {songs.Count}");

            JObject jObjectForAll = new()
            {
                { "pageNo", mState.CurrentPageNo },
                { "pageSize", mState.PageSize },
                { "totalRecords", mState.TotalRecords },
                { "totalPages", mState.TotalPages }
            };
            JObject jObject;
            JArray jArray = [];
            foreach (var song in songs)
            {
                jObject = JsonUtil.ConvertSongToJsonObject(song);
                jArray.Add(jObject);
            }
            jObjectForAll.Add("songs", jArray);

            return jObjectForAll;
        }

        private string GetNewSongsOrHotSong(int pageSize, int pageNo, string filter, int option)
        {
            Console.WriteLine("HttpGet[\"/NewSongs/{ pageSize}/{ pageNo}/{filter}\")]");
            string filterParam;
            if (string.IsNullOrEmpty(filter))
            {
                filterParam = "";
            }
            else
            {
                filterParam = filter.Trim();
            }
            StateOfRequest mState = new("")
            {
                PageSize = pageSize,
                CurrentPageNo = pageNo,
                QueryCondition = filterParam
            };

            List<Song> songs = _songsManager.GetOnePageOfNewSongsOrHotSongs(mState, option);
            JObject jObjectForAll = new()
            {
                { "pageNo", mState.CurrentPageNo },
                { "pageSize", mState.PageSize },
                { "totalRecords", mState.TotalRecords },
                { "totalPages", mState.TotalPages }
            };
            JObject jObject;
            JArray jArray = new JArray();
            foreach (var song in songs)
            {
                jObject = JsonUtil.ConvertSongToJsonObject(song);
                jArray.Add(jObject);
            }
            jObjectForAll.Add("songs", jArray);

            return jObjectForAll.ToString();
        }        
    }
}
