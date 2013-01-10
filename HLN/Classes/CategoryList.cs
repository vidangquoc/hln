using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLN.Classes
{
    class CategoryList
    {
        public List<Category> Categories = new List<Category>();

        public CategoryList() 
        {
 
        }

        public void GetCategoryList(string search)
        {
            this.Categories = Common.DataConnector.GetCategoryList(search);
        }

        public static Dictionary<int, Category> CountWords() 
        {
            return Common.DataConnector.CountWords();
        }
    }
}
