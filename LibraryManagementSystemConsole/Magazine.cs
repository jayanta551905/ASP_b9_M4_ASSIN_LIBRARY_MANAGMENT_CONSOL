using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemConsole
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public Magazine(string title, int itemId, int issueNumber, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Issue Number: {IssueNumber}");
        }
    }
}
