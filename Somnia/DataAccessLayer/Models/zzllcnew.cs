using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "zln_codart", "zln_fase", "codditt", "zln_codstab")]
[Table("zzllcnew")]
public partial class zzllcnew
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string zln_codart { get; set; } = null!;

    public short zln_llcode { get; set; }

    [Key]
    public short zln_fase { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    [Key]
    public short zln_codstab { get; set; }
}
