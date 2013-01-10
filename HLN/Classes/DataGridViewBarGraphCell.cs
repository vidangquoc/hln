using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace HLN.Classes
{
    class DataGridViewBarGraphCell : DataGridViewTextBoxCell
    {        
        protected override void Paint(
        Graphics graphics, 
        Rectangle clipBounds, 
        Rectangle cellBounds, 
        int rowIndex, 
        DataGridViewElementStates cellState, 
        object value, object formattedValue, 
        string errorText, 
        DataGridViewCellStyle cellStyle, 
        DataGridViewAdvancedBorderStyle advancedBorderStyle, 
        DataGridViewPaintParts paintParts)
        {
            
            //  Get the value of the cell:            
            string[] values = value.ToString().Split('-');
            int totalWords = Convert.ToInt32(values[0].Trim());
            int needReviewWords = Convert.ToInt32(values[1].Trim());
            int percent = Convert.ToInt32(needReviewWords * 100 / (totalWords != 0?totalWords:1));
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);

           

            decimal cellValue = percent;           
            if (cellValue == 0) cellValue = 1;

            const int HORIZONTALOFFSET = 1;
            const int SPACER = 4;

            //  Get the parent column and the maximum value:
            DataGridViewBarGraphColumn parent = (DataGridViewBarGraphColumn)this.OwningColumn;           
            long maxValue = 100;
            Font fnt = parent.InheritedStyle.Font;

            SizeF maxValueSize = graphics.MeasureString(maxValue.ToString(), fnt);
            float availableWidth = cellBounds.Width - maxValueSize.Width - SPACER - (HORIZONTALOFFSET * 2);
           
            cellValue = Convert.ToDecimal((Convert.ToDouble(cellValue) / maxValue) * availableWidth);

            const int VERTOFFSET = 4;           
            RectangleF newRect = new RectangleF(
                cellBounds.X + HORIZONTALOFFSET,
                cellBounds.Y + VERTOFFSET,
                Convert.ToSingle(cellValue),cellBounds.Height - (VERTOFFSET * 2)
                );            
            graphics.FillRectangle(Brushes.Red, newRect);

            

            
            //string cellText = formattedValue.ToString();
            string cellText = needReviewWords.ToString() + " (" + percent + "%)";
            SizeF textSize = graphics.MeasureString(cellText, fnt);

            //  Calculate where text would start:
            PointF textStart = new PointF(
               Convert.ToSingle(HORIZONTALOFFSET +
               cellValue + SPACER),
               (cellBounds.Height - textSize.Height) / 2);

            //  Calculate the correct color:
            Color textColor = parent.InheritedStyle.ForeColor;
            if ((cellState & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected)
            {
                textColor = parent.InheritedStyle.SelectionForeColor;
            }
            // Draw the text:
            using (SolidBrush brush = new SolidBrush(textColor))
            {
                graphics.DrawString(cellText, fnt, brush,cellBounds.X + textStart.X, cellBounds.Y + textStart.Y);
            }           
        }
    }
}
