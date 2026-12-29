using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelApprovalSystem.Repository.Models;

public partial class TravelRequest
{
    [Key]
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Country { get; set; } = null!;

    public DateOnly TravelStartDate { get; set; }

    public DateOnly TravelEndDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Purpose { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string RiskLevel { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Request")]
    public virtual ICollection<Approval> Approvals { get; set; } = new List<Approval>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("TravelRequests")]
    public virtual User Employee { get; set; } = null!;

    public string RowStatus { get; set; } = string.Empty;

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
