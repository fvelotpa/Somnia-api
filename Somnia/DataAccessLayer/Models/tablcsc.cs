using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("sc_codart", "sc_codmodulo", "codditt")]
[Table("tablcsc")]
public partial class tablcsc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string sc_codart { get; set; } = null!;

    [Key]
    public short sc_codmodulo { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_scntslicenza { get; set; }

    [Column(TypeName = "money")]
    public decimal sc_scntscanone { get; set; }
}
