using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "fd_tipork", "fd_anno", "fd_serie", "fd_numdoc", "codditt")]
[Table("GEFADI")]
public partial class GEFADI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string fd_tipork { get; set; } = null!;

    [Key]
    public short fd_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string fd_serie { get; set; } = null!;

    [Key]
    public int fd_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime fd_datdoc { get; set; }

    public int fd_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fd_descr { get; set; }

    [Column(TypeName = "money")]
    public decimal fd_totdoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string fd_flsel { get; set; } = null!;

    public short? fd_tipo { get; set; }
}
