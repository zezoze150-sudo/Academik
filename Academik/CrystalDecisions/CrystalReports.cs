using System;

namespace CrystalDecisions
{
    internal class CrystalReports
    {
        internal class Engine
        {
            internal class ReportDocument
            {
                public ReportDocument()
                {
                }

                public EventHandler InitReport { get; internal set; }
            }
        }
    }
}