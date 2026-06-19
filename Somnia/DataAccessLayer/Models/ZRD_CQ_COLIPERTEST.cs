using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDCOL", "IDTESCTR")]
[Table("ZRD_CQ_COLIPERTEST")]
public partial class ZRD_CQ_COLIPERTEST
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDCOL { get; set; }

    [Key]
    public int IDTESCTR { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Collegamento { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }
}
