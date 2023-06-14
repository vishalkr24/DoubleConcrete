using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Utility.Common
{

    public enum FormSetting
    {
        USER_MASTER_FORM = 2238,
        MOODIES_USER_FORM = 2240,
        CreateUser = 30314,
        USER_TOKEN_FORM = 2266,
        COUNSELLOR_FORM = 2242,
        ARTICLE_FORM = 2244,
        FORUM_MASTER_FORM = 2246,
        FORUM_VIEWS_FORM  = 2249,
        FORUM_LIKES_FORM  = 2248,
        FORUM_REPORT_FORM = 2251,
        FORUM_COMMENTS_FORM = 2247,
        FORUM_COMMENTS_LIKE_FORM = 2250,
        FORUM_COMMENTS_REPORT_FORM = 2250,
        USER_DAILY_EMOTION_TRACKER_FORM= 2258,
        USER_EMO_ISSUE_TRACK_FORM = 2259,
        USER_EMO_BM_TRACK_FORM = 2260,
        USER_EMO_PHYS_TRACK_FORM = 2261,
        EMOTION_DAILY_MOOD_FORM= 2254,
        COUSELLOR_SPECIALITY_FORM= 2271,
        USER_MSGBOX_LOG_FORM= 2272,
        USER_LEVEL2_TEST_FORM= 2265,
        LEVEL2_TEST_LOG_FORM= 2274,
        MOODIES_MATCH_FORM= 2279,
        MOODIES_CALENDAR_FORM= 2267,
        MOODIES_APP_FROM= 2268,
        COUNSELLING_SESSION_FORM= 2281,
        COUNSELLING_FEEDBACK_FORM= 2282,
        MOODIES_USER_ORDER_FORM= 2284,
        USER_LEDGER_MASTER_FORM= 2285,
        PAYMENT_TRACKER_FORM= 2287,
        NOTIFICATION_TRAN_FORM= 2290
    }

    public enum FormAction
    {
        Record = 32,
        Save = 1,
        Update = 2,
        ManageForm = 6,
        DeleteForm = 3
    }

    public enum FormRole
    {
        MOODIES_USER = 3,
        COUNSELLOR = 2,
        Admin = 1,
        GuestUser = 4
    }
}
