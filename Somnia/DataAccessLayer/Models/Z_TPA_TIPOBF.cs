using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("Z_TPA_CODDITT", "Z_TPA_TIPODOC", "Z_TPA_TIPOBF1")]
[Table("Z_TPA_TIPOBF")]
public partial class Z_TPA_TIPOBF
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string Z_TPA_CODDITT { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string Z_TPA_TIPODOC { get; set; } = null!;

    [Key]
    [Column("Z_TPA_TIPOBF")]
    public short Z_TPA_TIPOBF1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Z_TPA_DES { get; set; }
}
