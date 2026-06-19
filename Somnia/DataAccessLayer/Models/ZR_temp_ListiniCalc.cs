using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZR_temp_ListiniCalc")]
public partial class ZR_temp_ListiniCalc
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    public double? LavInt { get; set; }

    public double? LavEst { get; set; }

    public double? CostoMP { get; set; }

    public double? L_20 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ErrLavInt { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ErrLavEst { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ErrPrezzoMP { get; set; }
}
