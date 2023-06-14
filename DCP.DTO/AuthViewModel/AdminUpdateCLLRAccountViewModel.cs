using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.AuthViewModel
{
    public class AdminUpdateCLLRAccountViewModel
    {
        public string IS_ADMIN_APPROVED { get; set; }
        public string CLLR_IS_TEXT { get; set; }
        public string CLLR_IS_AUDIO { get; set; }
        public string CLLR_IS_VIDEO { get; set; }
        public string CLLR_RECOMMENDED { get; set; }
        public string CLLR_TEXT_MARKUP { get; set; }
        public string CLLR_VIDEO_MARKUP { get; set; }
        public string CLLR_AUDIO_MARKUP { get; set; }
        public string CLLR_USER_NAME { get; set; }
        public int Id { get; set; }
    }
}
