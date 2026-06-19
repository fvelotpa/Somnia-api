using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_progr")]
[Table("fenotifiche")]
public partial class fenotifiche
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int tb_progr { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tb_dtorains { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_letta { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    [Unicode(false)]
    public string? tb_msg { get; set; }
}
