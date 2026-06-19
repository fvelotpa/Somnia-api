using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_tpa_gruppi_new")]
public partial class Z_tpa_gruppi_new
{
    [StringLength(255)]
    public string? F1 { get; set; }

    [StringLength(255)]
    public string? F2 { get; set; }

    [StringLength(255)]
    public string? F3 { get; set; }

    [StringLength(255)]
    public string? F4 { get; set; }

    [StringLength(255)]
    public string? F5 { get; set; }

    [StringLength(255)]
    public string? F6 { get; set; }

    [StringLength(255)]
    public string? F7 { get; set; }
}
