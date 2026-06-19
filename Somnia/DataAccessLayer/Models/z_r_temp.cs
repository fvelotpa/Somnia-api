using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_r_temp")]
public partial class z_r_temp
{
    [StringLength(255)]
    public string? PRODOTTOFINITO { get; set; }

    [StringLength(255)]
    public string? LIV { get; set; }

    [StringLength(255)]
    public string? FIGLIO { get; set; }

    [StringLength(255)]
    public string? DESCR { get; set; }

    [StringLength(255)]
    public string? UM { get; set; }

    public double? QTA { get; set; }

    [StringLength(255)]
    public string? LIVSUP { get; set; }
}
