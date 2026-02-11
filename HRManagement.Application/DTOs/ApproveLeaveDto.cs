using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Application.DTOs
{
    public class ApproveLeaveDto
    {
        public int LeaveId { get; set; }
        public int ApprovedBy { get; set; }
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; }
    }
}
