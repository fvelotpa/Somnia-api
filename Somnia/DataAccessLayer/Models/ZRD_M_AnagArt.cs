using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codart")]
[Table("ZRD_M_AnagArt")]
public partial class ZRD_M_AnagArt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string codart { get; set; } = null!;

    [Unicode(false)]
    public string? NoteCross { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataNoteCross { get; set; }
}
