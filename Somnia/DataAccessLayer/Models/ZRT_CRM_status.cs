using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRT_CRM_status")]
public partial class ZRT_CRM_status
{
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string CodStatus { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? DescStatus { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? StatoOP { get; set; }
}
