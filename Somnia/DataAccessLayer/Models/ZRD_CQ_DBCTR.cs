using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDDBCTR", "CTRPADRE")]
[Table("ZRD_CQ_DBCTR")]
public partial class ZRD_CQ_DBCTR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDDBCTR { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string CTRPADRE { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? CTRFIGLI { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? NOTE { get; set; }

    public int? TIPO { get; set; }

    public int? Riga { get; set; }
}
