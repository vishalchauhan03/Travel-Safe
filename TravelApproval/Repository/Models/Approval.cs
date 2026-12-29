using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelApprovalSystem.Repository.Models;

public partial class Approval
{
    [Key]
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int ActionBy { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Comments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ActionDate { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("Approvals")]
    public virtual User ActionByNavigation { get; set; } = null!;

    [ForeignKey("RequestId")]
    [InverseProperty("Approvals")]
    public virtual TravelRequest Request { get; set; } = null!;
}
