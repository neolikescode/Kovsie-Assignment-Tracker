using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FIRSTBYTE_HACKATHON_2026
{
    class CstudentTracker
    {
        //Dat fields.
        private string _Module;
        private string _AssignmentName;

        // Stores the data fields and properties.
        public string Module
        {
            get { return _Module; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Empty Space!!!!");
                }
                else
                {
                    _Module = value;
                }
            }
        }
        public string AssignmentName
        {
            get { return _AssignmentName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Empty Space!!!!!");
                }
                else
                {
                    _AssignmentName = value;
                }
            }
        }
        public DateTime _DueDate { get; set; }
        public string _CompletionStatus { get; set; }
    }

}