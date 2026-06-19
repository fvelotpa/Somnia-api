using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codinef")]
[Table("ZRD_P_TabIneff")]
public partial class ZRD_P_TabIneff
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codinef { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? descInef { get; set; }
}
