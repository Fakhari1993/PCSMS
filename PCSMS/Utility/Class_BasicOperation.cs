using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PCSMS
{
   public static class Class_BasicOperation
    {
        public static Int16 _OrgCode;
        public static string _FinYear;
        public static string _UserName;
        public static void isEnter(char C)
        {
            if (C == 13)
                SendKeys.Send("{TAB}");
        }
        //تغییر زبان صفحه کلید
        public static void ChangeLanguage(string Culture)
        {
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo(Culture));
        }
        [Description("Control user input for non digits")]
        public static bool isNotDigit(char C)
        {
            if (!char.IsControl(C) && !char.IsDigit(C))
                return true;
            return false;
        }

        public static void FilterMultiColumns(object sender, string NameColumn, string CodeColumn)
        {
            if (!string.IsNullOrEmpty(CodeColumn) && ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).Text.All(char.IsDigit))
            {
                Janus.Windows.GridEX.GridEXFilterCondition filter = new Janus.Windows.GridEX.GridEXFilterCondition(((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).
                    DropDownList.RootTable.Columns[CodeColumn], Janus.Windows.GridEX.ConditionOperator.BeginsWith,
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).Text);

                ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender)
                    .DropDownList.ApplyFilter(filter);
                ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DropDownList.Update();
            }
            else
            {
                Janus.Windows.GridEX.GridEXFilterCondition filter = new Janus.Windows.GridEX.GridEXFilterCondition(((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).
                        DropDownList.RootTable.Columns[NameColumn], Janus.Windows.GridEX.ConditionOperator.Contains,
                        ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).Text);

                ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender)
                    .DropDownList.ApplyFilter(filter);
            }
        }

        public static void MultiColumnsRemoveFilter(object sender)
        {
            ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DropDownList.RemoveFilters();
        }
    }
}
