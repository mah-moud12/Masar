using Masar.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Shared
{
    public class EndUserQueryParams
    {
        public string? Search { get; set; }
        public SortedInfo Sort { get; set; }

        #region Pagination
        #region Page Index Validation
        private const int defaultPageIndex = 1;
        private int _pageIndex = defaultPageIndex;
        public int PageIndex
        {
            get { return _pageIndex; }
            set
            {
                if (value <= 0) _pageIndex = 1;
                else
                    _pageIndex = value;
            }
        }
        #endregion

        #region Page Size Validation
        private const int defaultPageSize = 5;
        private int maxPageSize = 10;
        private int _pageSize = defaultPageSize;
        public int PageSize
        {
            get { return _pageSize; }
            set
            {
                if (value <= 0)
                    _pageSize = defaultPageSize;
                else if (value > maxPageSize)
                    _pageSize = maxPageSize;
                else
                    _pageSize = value;
            }

        }
        #endregion
        #endregion
    }
}
