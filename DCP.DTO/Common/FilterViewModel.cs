using DCP.DTO.Article;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Common
{
    public class FilterViewModel
    {
        public int size { get; set; }
        public int page { get; set; }
        public List<SortDTOViewModel> sorters { get; set; }
    }

    public class CounselorFilterViewModel
    {
        public string service { get; set; }
        public DateTime? track_date { get; set; }
        public int size { get; set; }
        public int page { get; set; }
        public List<SortDTOViewModel> sorters { get; set; }
        public List<ColumnFilterViewModel> filters { get; set; }
        //public ColumnFilterViewModel filter { get; set; }
    }
    public class ForumMasterFilterViewModel
    {
        public int catId { get; set; }
        public int size { get; set; }
        public int page { get; set; }
        public List<SortDTOViewModel> sorters { get; set; }
        public List<ColumnFilterViewModel> filters { get; set; }
        //public ColumnFilterViewModel filter { get; set; }
    }

    public class ClientFilterViewModel: CommonFilterViewModel
    {
    }
    public class CllrActivityFilterViewModel : CommonFilterViewModel
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string CLLR_USER_ID { get; set; }
    }
    public class CommonFilterViewModel
    {
        public int size { get; set; }
        public int page { get; set; }
        public List<SortDTOViewModel> sorters { get; set; }
        public List<ColumnFilterViewModel> filters { get; set; }
        //public ColumnFilterViewModel filter { get; set; }
    }

    public class ColumnFilterViewModel
    {
        public string field { get; set; }
        public string type { get; set; }
        public string value { get; set; }
    }
}
