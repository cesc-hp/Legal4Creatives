using Evince.Utility;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Service Helper Class
    /// </summary>
    public static class Helper
    {
        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns></returns>
        public static SelectList GetStatus()
        {
            return new SelectList(new List<dynamic>
            {
                new { Text = DataStatus.Active, Value = (byte)DataStatus.Active},
                new { Text = DataStatus.Inactive, Value = (byte)DataStatus.Inactive}
            }, "Value", "Text");
        }

        public static SelectList GetSubscriptionStatus()
        {
            return new SelectList(new List<dynamic>
            {
                new { Text = SubscriptionDataStatus.Active, Value = (byte)SubscriptionDataStatus.Active},
                new { Text = SubscriptionDataStatus.Cancelled, Value = (byte)SubscriptionDataStatus.Cancelled}
            }, "Value", "Text");
        }
        public static SelectList LLCIdentifier()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)LLCIdentifiers.select},
                new { Text = "LLC", Value = (byte)LLCIdentifiers.LLC},
                new { Text = "L.L.C.", Value = (byte)LLCIdentifiers.LdotLdotCdot},
                new { Text = "Limited Liability Co.", Value = (byte)LLCIdentifiers.LimitedLiabilityCo},
                new { Text = "Limited Liability Company", Value = (byte)LLCIdentifiers.LimitedLiabilityCompany},
                new { Text = "Ltd. Liability Company", Value = (byte)LLCIdentifiers.LtdLiabilityCompany},
                new { Text = "Ltd. Liability Co.", Value = (byte)LLCIdentifiers.LtdLiabilityCo},
            }, "Value", "Text"); ;
        }

        public static SelectList FutureFileDateSelection()
        {
            return new SelectList(new List<dynamic>
            {
               // new { Text = "---Select---", Value = (sbyte)FutureFileDateSelect.select},
                new { Text = FutureFileDateSelect.Yes, Value = (byte)FutureFileDateSelect.Yes},
                new { Text = FutureFileDateSelect.No, Value = (byte)FutureFileDateSelect.No}
            }, "Value", "Text");
        }

        public static SelectList DateFillingSelectionList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)DateFillingSelection.select},
                new { Text = "Future File Date", Value = (byte)DateFillingSelection.FutureDate},
                new { Text = "Current Date", Value = (byte)DateFillingSelection.CurrentDate}
            }, "Value", "Text");
        }

        public static SelectList NatureOfWorkSelectList()
        {
            return new SelectList(new List<dynamic>
            {
               // new { Text = "---Select---", Value = (sbyte)NatureOfWork.select},
                new { Text = "Literary Work", Value = (byte)NatureOfWork.LiteraryWork},
                new { Text = "Work of the Visual Arts", Value = (byte)NatureOfWork.WorkForTheVisualArts},
                new { Text = "Sound Recording", Value = (byte)NatureOfWork.SoundRecording},
                new { Text = "Work of the Performing Arts", Value = (byte)NatureOfWork.WorkForThePerformingArts},
                new { Text = "Motion Picture/Audio Visual Work", Value = (byte)NatureOfWork.MotionPictureAudioVisualWork}
            }, "Value", "Text");
        }

        public static SelectList WorkMadeForHireSelectList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)WorkMadeForHire.select},
                new { Text = WorkMadeForHire.Yes, Value = (byte)WorkMadeForHire.Yes},
                new { Text = WorkMadeForHire.No, Value = (byte)WorkMadeForHire.No}
            }, "Value", "Text");
        }

        public static SelectList RegistrationOfWorkSelectList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)RegistrationOfWork.select},
                new { Text = RegistrationOfWork.Yes, Value = (byte)RegistrationOfWork.Yes},
                new { Text = RegistrationOfWork.No, Value = (byte)RegistrationOfWork.No}
            }, "Value", "Text");
        }

        public static SelectList WorkVersionSelectList()
        {
            return new SelectList(new List<dynamic>
            {
                // { Text = "---Select---", Value = (sbyte)WorkVersion.select},
                new { Text = WorkVersion.Yes, Value = (byte)WorkVersion.Yes},
                new { Text = WorkVersion.No, Value = (byte)WorkVersion.No}
            }, "Value", "Text");
        }

        public static SelectList LLCManagementStructureList()
        {
            return new SelectList(new List<dynamic>
            {
               // new { Text = "---Select---", Value = (sbyte)LLCManagementStructure.select},
                new { Text = "One Manager", Value = (byte)LLCManagementStructure.OneManager},
                new { Text = "More than One Manager", Value = (byte)LLCManagementStructure.MoreThanOneManager},
                new { Text = "All LLC Member(s)", Value = (byte)LLCManagementStructure.AllLLCMembers}
            }, "Value", "Text");
        }
        /// <summary>
        /// Gets the year.
        /// </summary>
        /// <returns></returns>
        public static SelectList GetYear()
        {
            List<int> years = Enumerable.Range(1980, DateTime.Now.Year - 1980 + 1).Reverse().ToList();
            var listYears = years.Select(year => new SelectListItem
            {
                Text = year.ToString(),
                Value = year.ToString()
            });
            return new SelectList(listYears, "Value", "Text");
        }

        /// <summary>
        /// Gets the months.
        /// </summary>
        /// <returns></returns>
        public static SelectList GetMonths()
        {
            //List<string> months=new List<string>();
            //int monthno = DateTime.Now.Month;
            //for (int month = 1; month <= monthno; month++)
            //{
            //    months.Add(DateTimeFormatInfo.CurrentInfo.GetMonthName(month));
            //}
            //var listMonths = months.Select(m => new SelectListItem
            //{
            //    Text = m.ToString(),
            //    Value = m.ToString()
            //});
            //return new SelectList(listMonths, "Value", "Text");
            var months = DateTimeFormatInfo
                       .InvariantInfo
                       .MonthNames
                       .Select((monthName, index) => new SelectListItem
                       {
                           Value = (index + 1).ToString(),
                           Text = monthName
                       });
            return new SelectList(months.Where(x => x.Value != "13")
                              .ToList(), "Value", "Text");


        }

        public static SelectList TradeMarkTypeList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)TradeMarkTypeEnum.select},
                new { Text = "Design Mark", Value = (byte)TradeMarkTypeEnum.DesignMark},
                new { Text = "Plain Word Mark", Value = (byte)TradeMarkTypeEnum.PlainWordMark},
                new { Text = "Trade Dress (look and feel of a company)", Value = (byte)TradeMarkTypeEnum.TradeDress}
            }, "Value", "Text");
        }

        public static SelectList OwnerOfTradeMarkList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)OwnerOfTradeMark.select},
                new { Text = "Individual/sole proprietorship", Value = (byte)OwnerOfTradeMark.IndividualSoleProprietor},
                new { Text = "Partnership", Value = (byte)OwnerOfTradeMark.Partnership},
                new { Text = "Corporation, or limited liability company", Value = (byte)OwnerOfTradeMark.CorporationOrLLC}
            }, "Value", "Text");
        }

        public static SelectList FedralApplicationList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)IsFedralApplication.select},
                new { Text = IsFedralApplication.Yes, Value = (byte)IsFedralApplication.Yes},
                new { Text = IsFedralApplication.No, Value = (byte)IsFedralApplication.No}
            }, "Value", "Text");
        }

        public static SelectList IncludeColorAsMarkList()
        {
            return new SelectList(new List<dynamic>
            {
                //new { Text = "---Select---", Value = (sbyte)IncludeColorAsMarkEnum.select},
                new { Text = IncludeColorAsMarkEnum.Yes, Value = (byte)IncludeColorAsMarkEnum.Yes},
                new { Text = IncludeColorAsMarkEnum.No, Value = (byte)IncludeColorAsMarkEnum.No}
            }, "Value", "Text");
        }


    }
}
