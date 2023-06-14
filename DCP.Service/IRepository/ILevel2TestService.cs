using FormGeneratorDTOs.DTOs;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.DTO.EmotionTrack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.IRepository
{
    public interface ILevel2TestService
    {
        Task<AddUpdateDelete> GetTest();
        Task<AddUpdateDelete> GetTestQuesAnswer(int testid);
        Task<AddUpdateDelete> SubmitLevel2Test(UserLevel2TestRequestViewModel model);
        Task<AddUpdateDelete> GetLevel2Result(int logid,string userName=null);
        Task<AddUpdateDelete> GetLevel2TestLog(string date, string userName = null);

    }
}
