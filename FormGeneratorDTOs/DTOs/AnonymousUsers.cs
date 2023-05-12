using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
    public class AnonymousUsers
    {
        public int ay_TableId { get; set; }
        public int action { get; set; }
        public int isayUpdatePassword { get; set; }
        public int users_tableId { get; set; }

        public string users_uid { get; set; }

        public string ay_fullname { get; set; }

        public string ay_name { get; set; }

        public string ay_password { get; set; }

        public string ay_created_at { get; set; }

        public string ay_updated_at { get; set; }

        public int ay_isactive { get; set; }

        public string ay_validtill { get; set; }
        public int res { get; set; }
        public string messgae { get; set; }
    }
}
