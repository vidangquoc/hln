using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLN.Classes;
using HLN.Interfaces;

namespace HLN.Classes
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalWords { get; set; }        
        public int NeedReviewedWords { get; set; }        
        public int NeedReviewedPercent { get; set; }        
        public string NeedReviewedText { get; set; }
        public int NewWords { get; set; }
        public int NewWordPercent { get; set; }
        public string NewWordText { get; set; }
        public int MemorizedWords { get; set; }
        public int MemorizedPercent { get; set; }
        public string MemorizedText { get; set; }
        public void Save()
        {
            Common.DataConnector.SaveCategory(this);
        }
        public Category Load(int Id)
        {
            return Common.DataConnector.LoadCategory(Id);
        }

        public List<int> Delete(ProcessUpdater updator = null)
        {
            return Common.DataConnector.DeleteCategory(this.Id, updator);
        }

        public void Merge(List<int> targetCategoryIds, ProcessUpdater updator = null)
        {
            Common.DataConnector.MergeCategories(this.Id, targetCategoryIds, updator);
        }
    }
}
