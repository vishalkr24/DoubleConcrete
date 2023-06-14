using DCP.DTO.Common;
using DCP.DTO.EmotionTrack;
using DCP.Security;
using DCP.Service.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;

namespace DCP.Controllers.API.v1
{
    [JwtAuthentication]
    public class Level2TestController : ApiController
    {
        private readonly ILevel2TestService level2TestService;

        public Level2TestController(ILevel2TestService level2TestService)
        {
            this.level2TestService = level2TestService;
        }

        #region Get Testdetails
        
        [HttpGet]
        public async Task<AddUpdateDelete> GetTest()
        {
            return await level2TestService.GetTest();
        }

        #endregion

        #region Get Testdetails with Question and Answer list
        /// <summary>
        /// Get level2 test question and option list
        /// </summary>
        /// <param name="id">pass test id</param>
        /// <returns></returns>
        
        [HttpGet]
        public async Task<AddUpdateDelete> GetTestQuesAnswer(int id)
        {
            return await level2TestService.GetTestQuesAnswer(id);
        }
        #endregion

        #region Level2 Test
        [HttpPost]
        public async Task<AddUpdateDelete> SubmitLevel2Test(UserLevel2TestRequestViewModel model)
        {
            return await level2TestService.SubmitLevel2Test(model);
        }

        /// <summary>
        /// get level 2 test by level2 test log id
        /// </summary>
        /// <param name="id">pass logid data</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<AddUpdateDelete> GetLevel2Result(int id)
        {
            return await level2TestService.GetLevel2Result(id);
        }


        [HttpPost]
        public async Task<AddUpdateDelete> GetLevel2Result(EDashboardRequestViewModel data)
        {
            string trackDate = data.TRACK_DATE.ToString("yyyy-MM-dd");
            return await level2TestService.GetLevel2TestLog(trackDate);
        }

        #endregion
    }
}
